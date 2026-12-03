using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Arma las escenas del juego desde código (Splash, Menú principal, Nivel 1 y Próximamente) y las guarda como
/// escenas normales de Unity, que luego se pueden abrir y ajustar en el editor.
/// Menú: Raíces de Luz > Construir escenas.
/// En consola: Unity -batchmode -quit -projectPath . -executeMethod ConstructorEscenas.ConstruirTodo
/// </summary>
public static class ConstructorEscenas
{
    const string Arte = "Assets/Art/";
    const string Escenas = "Assets/Scenes/";

    static Material matParticula;
    static PhysicsMaterial2D sinFriccion;
    static Font fuente;
    static int capaSuelo, capaJugador;

    // ======================================================================================
    // Entrada
    // ======================================================================================

    [MenuItem("Raices de Luz/Construir escenas")]
    public static void ConstruirTodo()
    {
        PrepararAssets();
        ConstruirSplash();
        ConstruirMenu();
        ConstruirNivel1();
        ConstruirNivel2();
        ConstruirNivel3();
        ConstruirProximamente();
        EditorBuildSettings.scenes = new[] { "Splash", "MenuPrincipal", "Nivel1", "Nivel2", "Nivel3", "Proximamente" }
            .Select(n => new EditorBuildSettingsScene(Escenas + n + ".unity", true)).ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Raíces de Luz: escenas construidas");
    }

    static void PrepararAssets()
    {
        // Reimporta cada textura para aplicar los ajustes de ImportadorArte (también a las que ya existían)
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetImporter.GetAtPath(ruta) is TextureImporter ti && (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single))
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.SaveAndReimport();
            }
        }
        // En Windows se usa solo DirectX 11: Unity 6.6 no logra compilar su shader interno de interfaz
        // (Internal-UIRDefault) para DirectX 12 y entonces dibuja paneles del editor en rosa
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { UnityEngine.Rendering.GraphicsDeviceType.Direct3D11 });

        capaSuelo = LayerMask.NameToLayer("Ground");
        capaJugador = LayerMask.NameToLayer("Player");

        fuente = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Baloo2.ttf");
        UIFabrica.Fuente = fuente;
        UIFabrica.SpriteBoton = S("UI/boton");
        UIFabrica.SpritePanel = S("UI/panel");
        UIFabrica.SpriteDialogo = S("UI/dialogo");
        UIFabrica.SpriteBlanco = S("UI/blanco");

        System.IO.Directory.CreateDirectory(Arte + "Materiales");
        string rutaMat = Arte + "Materiales/Particula.mat";
        matParticula = AssetDatabase.LoadAssetAtPath<Material>(rutaMat);
        if (matParticula == null)
        {
            matParticula = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            AssetDatabase.CreateAsset(matParticula, rutaMat);
        }
        matParticula.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Arte + "UI/particula.png");
        EditorUtility.SetDirty(matParticula);

        string rutaFis = Arte + "Materiales/SinFriccion.physicsMaterial2D";
        sinFriccion = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(rutaFis);
        if (sinFriccion == null)
        {
            sinFriccion = new PhysicsMaterial2D("SinFriccion") { friction = 0, bounciness = 0 };
            AssetDatabase.CreateAsset(sinFriccion, rutaFis);
        }
        System.IO.Directory.CreateDirectory(Escenas);
    }

    static Sprite S(string ruta)
    {
        string p = Arte + ruta;
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(p + ".png") ?? AssetDatabase.LoadAssetAtPath<Sprite>(p + ".jpg");
        if (s == null) Debug.LogError("No se encontró el sprite " + p);
        return s;
    }

    static Sprite[] Cuadros(string prefijo, int n) =>
        Enumerable.Range(0, n).Select(i => S($"Sprites/Lumi/lumi_{prefijo}_{i:00}")).ToArray();

    // ======================================================================================
    // Piezas comunes
    // ======================================================================================

    static void NuevaEscena() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

    static void Guardar(string nombre) => EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), Escenas + nombre + ".unity");

    static Camera Camara(Color fondo, float tamano = 5.6f)
    {
        var go = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        go.tag = "MainCamera";
        var c = go.GetComponent<Camera>();
        c.orthographic = true;
        c.orthographicSize = tamano;
        c.clearFlags = CameraClearFlags.SolidColor;
        c.backgroundColor = fondo;
        go.transform.position = new Vector3(0, 2.5f, -10);
        // Sin posprocesado: el juego no lo usa y en WebGL sus shaders no se incluyen
        var datos = go.AddComponent<UniversalAdditionalCameraData>();
        datos.renderPostProcessing = false;
        datos.antialiasing = AntialiasingMode.None;
        return c;
    }

    static void ConfigurarCapasDeLuz(Light2D luz)
    {
        // Que la luz afecte a todas las capas de orden (al crearla por código la lista queda vacía)
        var campo = typeof(Light2D).GetField("m_ApplyToSortingLayers", BindingFlags.NonPublic | BindingFlags.Instance);
        campo?.SetValue(luz, SortingLayer.layers.Select(l => l.id).ToArray());
    }

    static Light2D LuzGlobal(float intensidad, Color color)
    {
        var l = new GameObject("Luz global").AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Global;
        l.intensity = intensidad;
        l.color = color;
        ConfigurarCapasDeLuz(l);
        return l;
    }

    static Light2D LuzPunto(Transform padre, Vector3 pos, float radio, float intensidad, Color color)
    {
        var go = new GameObject("Luz");
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.pointLightOuterRadius = radio;
        l.pointLightInnerRadius = radio * 0.15f;
        l.intensity = intensidad;
        l.color = color;
        l.falloffIntensity = 0.7f;
        ConfigurarCapasDeLuz(l);
        return l;
    }

    static void SistemaEventos()
    {
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    static void ObjetoEfectos()
    {
        var e = new GameObject("Efectos").AddComponent<Efectos>();
        e.materialParticula = matParticula;
        e.fuente = fuente;
    }

    static SpriteRenderer Dibujo(string nombre, Sprite s, Transform padre, Vector3 pos, float escala, int orden, bool espejo = false)
    {
        var go = new GameObject(nombre);
        if (padre != null) go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localScale = Vector3.one * escala;
        var r = go.AddComponent<SpriteRenderer>();
        r.sprite = s;
        r.sortingOrder = orden;
        r.flipX = espejo;
        return r;
    }

    static ParticleSystem Particulas(string nombre, Transform padre, Vector3 pos, Color a, Color b, float vida, float vel,
        float tam, float grav, float porSeg, float radio, int orden, Vector3? caja = null)
    {
        var go = new GameObject(nombre);
        if (padre != null) go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var ps = go.AddComponent<ParticleSystem>();
        Efectos.Configurar(ps, matParticula, a, b, vida, vel, tam, grav, true, porSeg, 0, radio, orden);
        if (caja.HasValue)
        {
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Box;
            sh.scale = caja.Value;
        }
        var ruido = ps.noise;
        ruido.enabled = true;
        ruido.strength = 0.4f;
        ruido.frequency = 0.3f;
        return ps;
    }

    static ParticleSystem Luciernagas(Transform padre, Vector3 pos, Vector3 caja, float porSeg) =>
        Particulas("Luciernagas", padre, pos, new Color(0.6f, 1f, 0.45f), new Color(1f, 0.95f, 0.55f), 5f, 0.3f, 0.16f, -0.02f, porSeg, 1, 3, caja);

    /// <summary>Fondo que llena la pantalla de la cámara (con copias en espejo para el parallax).</summary>
    static Transform Fondo(string nombre, Sprite s, float alto, Vector3 centro, int copias, float factor, int orden)
    {
        var capa = new GameObject(nombre).transform;
        capa.position = centro;
        float escala = alto / s.bounds.size.y;
        float ancho = s.bounds.size.x * escala;
        for (int i = -copias; i <= copias; i++)
            Dibujo("Copia" + i, s, capa, new Vector3(i * ancho, 0, 0), escala, orden, i % 2 != 0);
        if (factor > 0)
        {
            var p = capa.gameObject.AddComponent<Parallax>();
            p.factor = factor;
            p.factorVertical = 0.95f;
            p.anchoCopia = ancho;
        }
        return capa;
    }

    /// <summary>Texto dentro del mundo (letreros, aviso "E").</summary>
    static Text TextoMundo(Transform padre, string texto, Vector3 pos, int tam, Vector2 tamPx, Color color, int orden = 30)
    {
        var go = new GameObject("Texto", typeof(RectTransform), typeof(Canvas));
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        c.sortingOrder = orden;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = tamPx;
        rt.localScale = Vector3.one * 0.01f;
        var t = UIFabrica.Texto("T", rt, texto, tam, color, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, tamPx);
        UIFabrica.Estirar((RectTransform)t.transform);
        return t;
    }

    // ======================================================================================
    // Splash
    // ======================================================================================

    static void ConstruirSplash()
    {
        NuevaEscena();
        Camara(new Color(0.05f, 0.04f, 0.1f));
        LuzGlobal(0.9f, new Color(0.9f, 0.9f, 1f));
        ObjetoEfectos();
        SistemaEventos();
        var fondo = Fondo("Fondo", S("Fondos/fondo_nivel1"), 11.4f, new Vector3(0, 2.5f, 0), 0, 0, -100);
        foreach (var r in fondo.GetComponentsInChildren<SpriteRenderer>()) r.color = new Color(0.55f, 0.55f, 0.7f);
        Luciernagas(null, new Vector3(0, 2.5f, 0), new Vector3(20, 10, 1), 10);

        var canvas = UIFabrica.Canvas("UI");
        var c = new Vector2(0.5f, 0.5f);
        var logo = UIFabrica.Imagen("Logo", canvas.transform, S("UI/logo"), Color.white, c, new Vector2(0, 60), new Vector2(900, 760));
        var aviso = UIFabrica.Rect("Aviso", canvas.transform, new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(1000, 80), typeof(CanvasGroup));
        UIFabrica.Texto("Texto", aviso, "Presiona cualquier tecla", 44, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(1000, 80));
        UIFabrica.Texto("Autor", canvas.transform, "Noé Chavero · Creación de Videojuegos", 28, new Color(1, 1, 1, 0.6f),
            TextAnchor.LowerRight, new Vector2(1, 0), new Vector2(-30, 24), new Vector2(900, 50));

        var sp = new GameObject("Splash").AddComponent<Splash>();
        sp.logo = (RectTransform)logo.transform;
        sp.aviso = aviso.GetComponent<CanvasGroup>();
        Guardar("Splash");
    }

    // ======================================================================================
    // Menú principal
    // ======================================================================================

    static void ConstruirMenu()
    {
        NuevaEscena();
        Camara(new Color(0.05f, 0.04f, 0.1f));
        LuzGlobal(0.75f, new Color(0.85f, 0.85f, 1f));
        ObjetoEfectos();
        SistemaEventos();
        Fondo("Fondo", S("Fondos/fondo_nivel1"), 11.4f, new Vector3(0, 2.5f, 0), 0, 0, -100);
        Luciernagas(null, new Vector3(0, 2.5f, 0), new Vector3(20, 10, 1), 14);

        // Lumi y el Abuelo Ceiba de adorno, sobre el piso del fondo
        var lumi = Dibujo("Lumi", S("Sprites/Lumi/lumi_reposo_00"), null, new Vector3(-6.2f, -3.0f, 0), 1.3f, 13);
        var anim = lumi.gameObject.AddComponent<AnimadorSprites>();
        anim.render = lumi;
        anim.animaciones = new[] { new AnimadorSprites.Animacion { nombre = "reposo", cuadros = Cuadros("reposo", 4), fps = 5 } };
        LuzPunto(lumi.transform, new Vector3(0, 1.3f, 0), 2.5f, 0.9f, new Color(0.6f, 1f, 0.5f));
        var ceiba = Dibujo("Ceiba", S("Sprites/Ceiba/ceiba_arbol"), null, new Vector3(-2.2f, -3.3f, 0), 0.95f, 5);
        // Franja de suelo y plantas por delante: las raíces quedan "dentro" de la tierra y no flotando
        var sueloMenu = Dibujo("Suelo", S("UI/blanco"), null, new Vector3(-4f, -3.55f, 0), 1, 11);
        sueloMenu.color = new Color(0.07f, 0.06f, 0.1f);
        sueloMenu.transform.localScale = new Vector3(14f / sueloMenu.sprite.bounds.size.x, 0.9f / sueloMenu.sprite.bounds.size.y, 1);
        var rndMenu = new System.Random(3);
        string[] plantasMenu = { "plat_pasto_a", "plat_pasto_b", "plat_pasto_c", "plat_arbusto_azul", "plat_flores_rosas", "plat_hongos_luz_a" };
        for (float x = -10.5f; x < 2.5f; x += 0.9f + (float)rndMenu.NextDouble() * 0.7f)
        {
            var sp = S("Sprites/Plataformas/" + plantasMenu[rndMenu.Next(plantasMenu.Length)]);
            float esc = 0.75f + (float)rndMenu.NextDouble() * 0.3f;
            var pl = Dibujo(sp.name, sp, null, new Vector3(x, -3.15f + sp.bounds.size.y * esc * 0.3f, 0), esc, 12, rndMenu.NextDouble() < 0.5);
            pl.color = new Color(0.8f, 0.8f, 0.9f);
        }
        LuzPunto(ceiba.transform, new Vector3(0, 4.5f, 0), 6f, 0.8f, new Color(1f, 0.85f, 0.55f));
        Particulas("Polen", ceiba.transform, new Vector3(0, 5f, 0), new Color(1f, 0.85f, 0.4f), new Color(1f, 0.6f, 0.8f), 4f, 0.4f, 0.14f, 0.05f, 8, 2.5f, 8);

        var canvas = UIFabrica.Canvas("UI");
        var t = canvas.transform;
        UIFabrica.Imagen("Logo", t, S("UI/logo"), Color.white, new Vector2(0.72f, 0.5f), new Vector2(0, 250), new Vector2(620, 520))
            .gameObject.AddComponent<Flotar>().altura = 6f;

        var col = new Vector2(0.72f, 0.5f);
        var tam = new Vector2(460, 92);
        var jugar = UIFabrica.Boton("Jugar", t, "Jugar", col, new Vector2(0, -50), tam, 44);
        var continuar = UIFabrica.Boton("Continuar", t, "Continuar", col, new Vector2(0, -155), tam, 40);
        var opciones = UIFabrica.Boton("Opciones", t, "Opciones", col, new Vector2(0, -260), tam, 40);
        var creditos = UIFabrica.Boton("Creditos", t, "Créditos", col, new Vector2(0, -365), tam, 40);
        var salir = UIFabrica.Boton("Salir", t, "Salir", col, new Vector2(0, -470), tam, 40);
        UIFabrica.Texto("Version", t, "Versión 1.0", 26, new Color(1, 1, 1, 0.55f), TextAnchor.LowerLeft,
            new Vector2(0, 0), new Vector2(24, 20), new Vector2(700, 50));

        var opc = UIFabrica.PanelOpciones(t);
        var cred = Creditos(t, out var cerrarCred);

        var m = new GameObject("Menu").AddComponent<MenuPrincipal>();
        m.jugar = jugar; m.continuar = continuar; m.opciones = opciones; m.creditos = creditos; m.salir = salir;
        m.textoContinuar = continuar.GetComponentInChildren<Text>();
        m.panelOpciones = opc;
        m.panelCreditos = cred;
        m.cerrarCreditos = cerrarCred;
        Guardar("MenuPrincipal");
    }

    static GameObject Creditos(Transform padre, out Button cerrar)
    {
        var v = UIFabrica.Ventana("PanelCreditos", padre, new Vector2(1250, 880), out var raiz);
        var c = new Vector2(0.5f, 0.5f);
        UIFabrica.Texto("Titulo", v, "Créditos", 64, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 360), new Vector2(1100, 90));

        // Área con desplazamiento (rueda del mouse o arrastrar): el texto nunca queda detrás del botón
        var area = UIFabrica.Rect("Area", v, c, new Vector2(-10, 10), new Vector2(1120, 560), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
        var fondoArea = area.GetComponent<Image>();
        fondoArea.sprite = UIFabrica.SpriteBlanco; fondoArea.color = new Color(0, 0, 0, 0.18f);
        var contenido = UIFabrica.Rect("Contenido", area, new Vector2(0.5f, 1), Vector2.zero, new Vector2(1060, 0), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contenido.anchorMin = new Vector2(0, 1); contenido.anchorMax = new Vector2(1, 1); contenido.offsetMin = new Vector2(30, 0); contenido.offsetMax = new Vector2(-50, 0);
        var vl = contenido.GetComponent<VerticalLayoutGroup>();
        vl.padding = new RectOffset(0, 0, 20, 30); vl.childControlHeight = true; vl.childControlWidth = true; vl.childForceExpandHeight = false;
        contenido.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        UIFabrica.Texto("Texto", contenido,
            "<color=#FFE07A>Autor</color>\nNoé Chavero (@SekiroK5): diseño, historia, programación, arte y sonido\n\n" +
            "<color=#FFE07A>Herramientas</color>\nUnity 6.6\nGoogle Flow (Nano Banana): personajes, sprites, fondos y logotipo\nVisual Studio Code · Git y GitHub · itch.io\n\n" +
            "<color=#FFE07A>Recursos externos</color>\nFuente Baloo 2, de Ek Type (SIL Open Font License 1.1)\nArte generado con Google Flow a partir de mis descripciones (uso conforme a sus términos)\nMúsica y efectos: sintetizados por código para este juego\n\n" +
            "<color=#FFE07A>Contenido educativo</color>\nLa fotosíntesis: lo que entra a la planta, lo que produce,\nlo que la contamina y cómo se reparte la energía\n\n" +
            "<color=#FFE07A>Materia</color>\nCreación de Videojuegos · Recuperación 1, Unidad 2",
            32, UIFabrica.ColorTexto, TextAnchor.UpperCenter, c, Vector2.zero, new Vector2(1060, 100));

        // Barra de desplazamiento a la derecha
        var barra = UIFabrica.Rect("Barra", area, new Vector2(1, 0.5f), new Vector2(-6, 0), new Vector2(16, 540), typeof(Image), typeof(Scrollbar));
        barra.GetComponent<Image>().sprite = UIFabrica.SpriteBlanco; barra.GetComponent<Image>().color = new Color(1, 1, 1, 0.12f);
        var zona = UIFabrica.Rect("Zona", barra, c, Vector2.zero, Vector2.zero); UIFabrica.Estirar(zona);
        var manija = UIFabrica.Imagen("Manija", zona, UIFabrica.SpriteBlanco, new Color(0.7f, 1f, 0.55f, 0.8f), c, Vector2.zero, Vector2.zero);
        UIFabrica.Estirar((RectTransform)manija.transform);
        manija.raycastTarget = true;
        var sb = barra.GetComponent<Scrollbar>();
        sb.handleRect = (RectTransform)manija.transform; sb.targetGraphic = manija; sb.direction = Scrollbar.Direction.BottomToTop;

        var scroll = area.GetComponent<ScrollRect>();
        scroll.content = contenido; scroll.viewport = area; scroll.horizontal = false; scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped; scroll.scrollSensitivity = 30;
        scroll.verticalScrollbar = sb; scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

        UIFabrica.Texto("Ayuda", v, "Usa la rueda del mouse para ver todo", 22, new Color(1, 1, 1, 0.5f), TextAnchor.MiddleCenter, c, new Vector2(0, -300), new Vector2(800, 30));
        cerrar = UIFabrica.Boton("Cerrar", v, "Volver", c, new Vector2(0, -370), new Vector2(320, 84));
        return raiz;
    }

    // ======================================================================================
    // Nivel 1: El Despertar
    // ======================================================================================

    static Transform mundo, decoracion, gotas;

    static void ConstruirNivel1()
    {
        NuevaEscena();
        var cam = Camara(new Color(0.07f, 0.06f, 0.13f));
        LuzGlobal(0.82f, new Color(0.85f, 0.88f, 1f));
        ObjetoEfectos();
        SistemaEventos();

        mundo = new GameObject("Mundo").transform;
        decoracion = new GameObject("Decoracion").transform;
        gotas = new GameObject("Rocio").transform;

        Fondo("Fondo", S("Fondos/fondo_nivel1"), 12.5f, new Vector3(0, 2.6f, 0), 2, 0.85f, -100);
        var luc = Luciernagas(cam.transform, new Vector3(0, 0, 10), new Vector3(22, 12, 1), 6);
        luc.GetComponent<ParticleSystemRenderer>().sortingOrder = 2;

        // ---------- Suelo, charcos y plataformas ----------
        Suelo(-8f, 20f, 0f);
        Charco(20f, 23.5f);
        Suelo(23.5f, 44f, 0f);
        Charco(44f, 48.5f);
        Suelo(48.5f, 70f, 1f);
        Charco(70f, 74f);
        Suelo(74f, 100f, 0f);

        var troncoTutorial = Plataforma("Tronco tutorial", "plat_tronco_a", 11.5f, 1.4f, 0.21f);
        Plataforma("Tronco alto", "plat_tronco_b", 22.5f, 4.6f, 0.20f);
        Plataforma("Roca alta", "plat_roca_a", 26f, 5.3f, 0.05f);
        Plataforma("Tronco", "plat_tronco_c", 30f, 1.8f, 0.20f);
        HongoGigante(38f, 0f);
        Plataforma("Roca", "plat_roca_b", 41.8f, 4.2f, 0.05f);
        Plataforma("Piedra del charco", "plat_roca_a", 46.2f, 0.9f, 0.05f, 0.75f);
        Plataforma("Roca muy alta", "plat_roca_b", 57.5f, 6.6f, 0.05f);
        Plataforma("Tronco muy alto", "plat_tronco_a", 61.5f, 6f, 0.21f);
        Plataforma("Escalón 1", "plat_tronco_b", 80f, 1.5f, 0.20f);
        Plataforma("Escalón 2", "plat_tronco_c", 83.8f, 3f, 0.20f);
        Plataforma("Escalón 3", "plat_roca_a", 87.6f, 4.5f, 0.05f);

        // Paredes invisibles y caída general
        Pared(-7.5f); Pared(99.5f);
        var caida = new GameObject("Caida general", typeof(BoxCollider2D), typeof(ZonaCaida));
        caida.transform.SetParent(mundo, false);
        caida.transform.position = new Vector3(46, -7, 0);
        var cc = caida.GetComponent<BoxCollider2D>(); cc.isTrigger = true; cc.size = new Vector2(120, 2);

        // ---------- Rocío (16 gotas, se necesitan 10) ----------
        var primera = Gota(15.5f, 0.9f);
        Gota(22.5f, 5.5f); Gota(26f, 6.2f);
        Gota(27.5f, 0.9f); Gota(30f, 2.7f); Gota(34f, 0.9f);
        Gota(38f, 3.2f); Gota(41.8f, 5.1f);
        Gota(46.2f, 1.9f);
        Gota(57.5f, 7.5f); Gota(61.5f, 6.9f); Gota(65f, 1.9f); Gota(68f, 1.9f);
        Gota(80f, 2.4f); Gota(83.8f, 3.9f); Gota(87.6f, 5.4f);

        // ---------- Flores, brotes y letreros ----------
        var florTutorial = Flor(19f, 0f);
        Flor(35.5f, 0f);
        Flor(55f, 1f);
        // Semillas secretas: muy altas, solo se alcanzan con el impulso de las flores 2 y 3
        Secreta(35.5f, 6.7f);
        Secreta(55f, 7.6f);
        Flor(91f, 0f);
        Brote(25f, 0f);
        Brote(50.5f, 1f);
        Brote(76f, 0f);

        Letrero(2.5f, 0f, "A / D\ncaminar");
        Letrero(8.8f, 0f, "ESPACIO\nsaltar");
        Letrero(17.2f, 0f, "E\ndespertar");

        var objetivoMover = new GameObject("Objetivo: caminar").transform;
        objetivoMover.SetParent(mundo, false);
        objetivoMover.position = new Vector3(6.5f, 0.6f, 0);
        Dibujo("Hongos de luz", S("Sprites/Plataformas/plat_hongos_luz_a"), objetivoMover, new Vector3(0, -0.35f, 0), 1.1f, 8);
        LuzPunto(objetivoMover, new Vector3(0, 0, 0), 2.2f, 1f, new Color(0.5f, 1f, 0.9f));

        Decorar();

        // ---------- Abuelo Ceiba (meta) ----------
        var ceiba = new GameObject("Abuelo Ceiba (meta)").transform;
        ceiba.SetParent(mundo, false);
        ceiba.position = new Vector3(95.5f, 0, 0);
        // Hundido en la tierra: las puntas de las raíces quedan detrás del pasto (el suelo se dibuja encima)
        var arbol = Dibujo("Arbol", S("Sprites/Ceiba/ceiba_dormido"), ceiba, new Vector3(0, -0.95f, 0), 1.05f, 6);
        var luzCeiba = LuzPunto(ceiba, new Vector3(0, 4f, 0), 8f, 0.2f, new Color(1f, 0.85f, 0.55f));
        var polen = Particulas("Polen", ceiba, new Vector3(0, 5.5f, 0), new Color(1f, 0.85f, 0.4f), new Color(1f, 0.6f, 0.8f), 4f, 0.6f, 0.2f, 0.05f, 25, 2.8f, 9);
        var meta = ceiba.gameObject.AddComponent<MetaCeiba>();
        var mc = ceiba.gameObject.AddComponent<BoxCollider2D>();
        mc.isTrigger = true; mc.size = new Vector2(4.5f, 3f); mc.offset = new Vector2(-0.5f, 1.5f);
        meta.arbol = arbol;
        meta.dormido = S("Sprites/Ceiba/ceiba_dormido");
        meta.despierto = S("Sprites/Ceiba/ceiba_arbol");
        meta.luz = luzCeiba;
        meta.polen = polen;

        // ---------- Lumi ----------
        var lumi = CrearLumi(new Vector3(0, 0.05f, 0));

        // ---------- Cámara ----------
        var seg = cam.gameObject.AddComponent<CamaraSeguir>();
        seg.objetivo = lumi.transform;
        seg.limiteIzquierdo = -7.5f; seg.limiteDerecho = 99.5f; seg.limiteInferior = 3.4f; seg.limiteSuperior = 12f;
        seg.alturaExtra = 3.4f;
        cam.transform.position = new Vector3(0, 2.5f, -10);

        // ---------- Flecha de objetivo ----------
        var flecha = Dibujo("Flecha objetivo", S("UI/flecha"), null, Vector3.zero, 0.7f, 50);
        var ind = flecha.gameObject.AddComponent<IndicadorObjetivo>();
        ind.render = flecha;

        // ---------- Interfaz y controlador ----------
        var nivel = new GameObject("ControladorNivel").AddComponent<ControladorNivel>();
        nivel.numeroNivel = 1;
        nivel.nombreNivel = "El Despertar";
        nivel.lumi = lumi;
        nivel.musica = Tema.Bosque;
        var tutorial = nivel.gameObject.AddComponent<TutorialNivel1>();
        ConstruirInterfazNivel(nivel, tutorial, "Nivel 1 · El Despertar");

        tutorial.lumi = lumi;
        tutorial.objetivoMover = objetivoMover;
        tutorial.troncoSalto = troncoTutorial;
        tutorial.primeraGota = primera.transform;
        tutorial.florTutorial = florTutorial;
        tutorial.meta = ceiba;
        tutorial.indicador = ind;
        meta.tutorial = tutorial;

        Guardar("Nivel1");
    }

    static ControlLumi CrearLumi(Vector3 pos)
    {
        var go = new GameObject("Lumi");
        go.layer = capaJugador;
        go.transform.position = pos;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3.2f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = go.AddComponent<CapsuleCollider2D>();
        col.size = new Vector2(0.72f, 1.1f);
        col.offset = new Vector2(0, 0.57f);
        col.sharedMaterial = sinFriccion;

        var visual = new GameObject("Visual").transform;
        visual.SetParent(go.transform, false);
        var sr = Dibujo("Sprite", S("Sprites/Lumi/lumi_reposo_00"), visual, Vector3.zero, 1f, 20);
        var anim = sr.gameObject.AddComponent<AnimadorSprites>();
        anim.render = sr;
        anim.animaciones = new[]
        {
            new AnimadorSprites.Animacion { nombre = "reposo", cuadros = Cuadros("reposo", 4), fps = 6 },
            new AnimadorSprites.Animacion { nombre = "caminar", cuadros = Cuadros("caminar", 4), fps = 10 },
            new AnimadorSprites.Animacion { nombre = "salto", cuadros = Cuadros("salto", 4), fps = 10, bucle = false },
            new AnimadorSprites.Animacion { nombre = "lanzar", cuadros = Cuadros("lanzar", 3), fps = 12, bucle = false },
            new AnimadorSprites.Animacion { nombre = "feliz", cuadros = Cuadros("feliz", 1), fps = 1 },
        };
        LuzPunto(go.transform, new Vector3(0, 1.2f, 0), 3f, 0.7f, new Color(0.6f, 1f, 0.5f));
        var brillo = Particulas("Chispas del brote", go.transform, new Vector3(0, 1.25f, 0), new Color(0.6f, 1f, 0.45f), new Color(1f, 1f, 0.6f), 1f, 0.4f, 0.1f, -0.05f, 4, 0.15f, 21);
        brillo.GetComponent<ParticleSystemRenderer>().sortingOrder = 21;

        var c = go.AddComponent<ControlLumi>();
        c.animador = anim;
        c.visual = visual;
        c.capaSuelo = 1 << capaSuelo;
        return c;
    }

    // ---------- Construcción del mundo ----------

    static void Suelo(float x0, float x1, float y)
    {
        var suelo = new GameObject($"Suelo {x0:0}-{x1:0}").transform;
        suelo.SetParent(mundo, false);
        suelo.gameObject.layer = capaSuelo;
        var col = suelo.gameObject.AddComponent<BoxCollider2D>();
        col.size = new Vector2(x1 - x0, 4f);
        col.offset = new Vector2((x0 + x1) / 2, y - 2f);
        col.sharedMaterial = sinFriccion;

        var izq = S("Sprites/Plataformas/plat_suelo_izq");
        var med = S("Sprites/Plataformas/plat_suelo_medio");
        var der = S("Sprites/Plataformas/plat_suelo_der");
        Pieza(suelo, izq, x0 + izq.bounds.size.x / 2 - 0.05f, y, 0.18f, 11);
        Pieza(suelo, der, x1 - der.bounds.size.x / 2 + 0.05f, y, 0.17f, 11);
        float inicio = x0 + izq.bounds.size.x - 0.15f, fin = x1 - der.bounds.size.x + 0.15f;
        // Las piezas se enciman un poco para que no se noten las orillas entre una y otra
        float w = med.bounds.size.x - 0.5f;
        int n = Mathf.Max(1, Mathf.CeilToInt((fin - inicio) / w));
        float paso = (fin - inicio) / n;
        for (int i = 0; i < n; i++) Pieza(suelo, med, inicio + paso * (i + 0.5f), y, 0.10f, 10 + (i % 2), 1f);

        // Relleno de tierra oscura debajo de las piezas
        float altoPieza = med.bounds.size.y;
        var tierra = Dibujo("Tierra", S("UI/blanco"), suelo, Vector3.zero, 1, 9);
        tierra.color = new Color(0.1f, 0.07f, 0.11f);
        float top = y - altoPieza * 0.8f;
        tierra.transform.position = new Vector3((x0 + x1) / 2, (top - 12f) / 2, 0);
        tierra.transform.localScale = new Vector3((x1 - x0 - 0.5f) / tierra.sprite.bounds.size.x, (top + 12f) / tierra.sprite.bounds.size.y, 1);
        // Franja de tierra por encima de la parte baja de las piezas: así no se notan las uniones entre bloques
        var cubre = Dibujo("Tierra continua", S("UI/blanco"), suelo, Vector3.zero, 1, 12);
        cubre.color = new Color(0.1f, 0.07f, 0.11f);
        float arriba = y - 0.42f, abajo = y - altoPieza;
        cubre.transform.position = new Vector3((x0 + x1) / 2, (arriba + abajo) / 2, 0);
        cubre.transform.localScale = new Vector3((x1 - x0 - 0.9f) / cubre.sprite.bounds.size.x, (arriba - abajo) / cubre.sprite.bounds.size.y, 1);
    }

    static void Pieza(Transform padre, Sprite s, float x, float ySuperficie, float lineaPasto, int orden, float escalaX = 1)
    {
        float h = s.bounds.size.y;
        var r = Dibujo(s.name, s, padre, Vector3.zero, 1, orden);
        r.transform.position = new Vector3(x, ySuperficie + lineaPasto * h - h / 2 + 0.05f, 0);
        r.transform.localScale = new Vector3(escalaX, 1, 1);
    }

    static void Charco(float x0, float x1)
    {
        var ch = new GameObject($"Charco {x0:0}-{x1:0}").transform;
        ch.SetParent(mundo, false);
        float cx = (x0 + x1) / 2, ancho = x1 - x0;
        var agua = Dibujo("Agua", S("Sprites/Plataformas/plat_charco_b"), ch, new Vector3(cx, -1.6f, 0), 1, 8);
        agua.transform.localScale = new Vector3((ancho + 0.8f) / agua.sprite.bounds.size.x, 1.2f, 1);
        var tierra = Dibujo("Fondo del charco", S("UI/blanco"), ch, new Vector3(cx, -7.5f, 0), 1, 7);
        tierra.color = new Color(0.1f, 0.07f, 0.11f);
        tierra.transform.localScale = new Vector3((ancho + 0.6f) / tierra.sprite.bounds.size.x, 11.5f / tierra.sprite.bounds.size.y, 1);
        var zona = new GameObject("Zona de caida", typeof(BoxCollider2D), typeof(ZonaCaida));
        zona.transform.SetParent(ch, false);
        zona.transform.position = new Vector3(cx, -1.8f, 0);
        var c = zona.GetComponent<BoxCollider2D>(); c.isTrigger = true; c.size = new Vector2(ancho + 0.4f, 1.2f);
        Particulas("Burbujas", ch, new Vector3(cx, -1.3f, 0), new Color(0.4f, 0.5f, 0.6f, 0.6f), new Color(0.5f, 0.7f, 0.6f, 0.5f), 1.5f, 0.3f, 0.12f, -0.1f, 3, ancho * 0.4f, 9);
    }

    static Collider2D Plataforma(string nombre, string sprite, float x, float ySuperficie, float lineaPasto, float escala = 1f)
    {
        var s = S("Sprites/Plataformas/" + sprite);
        float h = s.bounds.size.y * escala, w = s.bounds.size.x * escala;
        var r = Dibujo(nombre, s, mundo, Vector3.zero, escala, 12);
        float arriba = h / 2 - lineaPasto * h;
        r.transform.position = new Vector3(x, ySuperficie - arriba, 0);
        r.gameObject.layer = capaSuelo;
        var col = r.gameObject.AddComponent<BoxCollider2D>();
        col.size = new Vector2(w * 0.86f, 0.35f) / escala;
        col.offset = new Vector2(0, arriba - 0.175f) / escala;
        col.usedByEffector = true;
        col.sharedMaterial = sinFriccion;
        var ef = r.gameObject.AddComponent<PlatformEffector2D>();
        ef.useOneWay = true; ef.useColliderMask = false;
        ef.surfaceArc = 150;
        return col;
    }

    static void HongoGigante(float x, float ySuelo)
    {
        var s = S("Sprites/Plataformas/plat_hongo_gigante");
        float escala = 1.25f;
        var r = Dibujo("Hongo gigante", s, mundo, Vector3.zero, escala, 12);
        float h = s.bounds.size.y * escala;
        r.transform.position = new Vector3(x, ySuelo + h / 2 - 0.1f, 0);
        r.gameObject.layer = capaSuelo;
        var col = r.gameObject.AddComponent<BoxCollider2D>();
        float arriba = h / 2 - 0.12f * h;
        col.size = new Vector2(s.bounds.size.x * 0.85f, 0.35f);
        col.offset = new Vector2(0, (arriba - 0.175f) / escala);
        col.usedByEffector = true;
        var ef = r.gameObject.AddComponent<PlatformEffector2D>();
        ef.useOneWay = true; ef.useColliderMask = false; ef.surfaceArc = 150;
        LuzPunto(r.transform, new Vector3(0, 0.3f, 0), 2.5f, 0.5f, new Color(0.7f, 0.9f, 1f));
    }

    static void Pared(float x)
    {
        var p = new GameObject("Pared", typeof(BoxCollider2D));
        p.transform.SetParent(mundo, false);
        p.transform.position = new Vector3(x, 10, 0);
        p.GetComponent<BoxCollider2D>().size = new Vector2(1, 40);
    }

    static Rocio Gota(float x, float y)
    {
        var go = new GameObject("Gota de rocio");
        go.transform.SetParent(gotas, false);
        go.transform.position = new Vector3(x, y, 0);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true; col.radius = 0.45f;
        var sr = Dibujo("Sprite", S("Sprites/Objetos/obj_rocio"), go.transform, new Vector3(0, -0.35f, 0), 0.45f, 15);
        var f = sr.gameObject.AddComponent<Flotar>();
        f.altura = 0.12f; f.pulso = 0.05f;
        LuzPunto(go.transform, Vector3.zero, 1.4f, 0.8f, new Color(0.45f, 0.75f, 1f));
        return go.AddComponent<Rocio>();
    }

    static void Secreta(float x, float y)
    {
        var go = new GameObject("Semilla secreta");
        go.transform.SetParent(gotas, false);
        go.transform.position = new Vector3(x, y, 0);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true; col.radius = 0.55f;
        var sr = Dibujo("Sprite", S("Sprites/Objetos/obj_semilla_luz"), go.transform, new Vector3(0, -0.45f, 0), 0.55f, 15);
        var f = sr.gameObject.AddComponent<Flotar>();
        f.altura = 0.15f; f.pulso = 0.08f;
        LuzPunto(go.transform, Vector3.zero, 2.8f, 1.2f, new Color(1f, 0.85f, 0.35f));
        Particulas("Brillo", go.transform, Vector3.zero, new Color(1f, 0.9f, 0.4f), new Color(1f, 1f, 0.8f), 1.2f, 0.6f, 0.14f, -0.1f, 10, 0.4f, 16);
        go.AddComponent<SemillaSecreta>();
    }

    static FlorDormida Flor(float x, float ySuelo)
    {
        var go = new GameObject("Flor dormida");
        go.transform.SetParent(mundo, false);
        go.transform.position = new Vector3(x, ySuelo, 0);
        var sr = Dibujo("Sprite", S("Sprites/Objetos/obj_flor_dormida"), go.transform, new Vector3(0, -0.05f, 0), 0.75f, 14);
        var flor = go.AddComponent<FlorDormida>();
        flor.render = sr;
        flor.dormida = S("Sprites/Objetos/obj_flor_dormida");
        flor.media = S("Sprites/Objetos/obj_flor_media");
        flor.abierta = S("Sprites/Objetos/obj_flor_abierta");
        flor.luz = LuzPunto(go.transform, new Vector3(0, 1f, 0), 2.6f, 0f, new Color(1f, 0.55f, 0.8f));

        var tramp = new GameObject("Trampolin");
        tramp.transform.SetParent(go.transform, false);
        tramp.transform.localPosition = new Vector3(0, 1.15f, 0);
        tramp.layer = capaSuelo;
        var tc = tramp.AddComponent<BoxCollider2D>();
        tc.size = new Vector2(1.3f, 0.3f); tc.offset = new Vector2(0, -0.15f);
        tc.usedByEffector = true;
        var ef = tramp.AddComponent<PlatformEffector2D>();
        ef.useOneWay = true; ef.useColliderMask = false; ef.surfaceArc = 160;
        var t = tramp.AddComponent<Trampolin>();
        t.visual = sr.transform;
        flor.trampolin = tramp;

        flor.aviso = AvisoTecla(go.transform, new Vector3(0, 2.1f, 0), "E");
        return flor;
    }

    static GameObject AvisoTecla(Transform padre, Vector3 pos, string tecla)
    {
        var go = new GameObject("Aviso " + tecla);
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        var fondo = Dibujo("Tecla", S("UI/boton"), go.transform, Vector3.zero, 1, 29);
        fondo.drawMode = SpriteDrawMode.Sliced;
        fondo.size = new Vector2(0.75f, 0.75f);
        TextoMundo(go.transform, tecla, new Vector3(0, 0.02f, 0), 52, new Vector2(80, 80), UIFabrica.ColorDorado);
        go.AddComponent<Flotar>().altura = 0.08f;
        return go;
    }

    static void Brote(float x, float ySuelo)
    {
        var go = new GameObject("Brote (punto de control)");
        go.transform.SetParent(mundo, false);
        go.transform.position = new Vector3(x, ySuelo, 0);
        var sr = Dibujo("Sprite", S("Sprites/Objetos/obj_brote_apagado"), go.transform, new Vector3(0, -0.05f, 0), 0.6f, 13);
        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true; col.size = new Vector2(1.2f, 16f); col.offset = new Vector2(0, 7.5f);  // Toda la altura: se activa aunque Lumi pase por arriba
        var cp = go.AddComponent<Checkpoint>();
        cp.render = sr;
        cp.apagado = S("Sprites/Objetos/obj_brote_apagado");
        cp.encendido = S("Sprites/Objetos/obj_brote_encendido");
        cp.luz = LuzPunto(go.transform, new Vector3(0, 0.6f, 0), 2.2f, 1f, new Color(0.55f, 1f, 0.45f));
    }

    static void Letrero(float x, float ySuelo, string texto)
    {
        var s = S("Sprites/Plataformas/plat_letrero");
        var r = Dibujo("Letrero", s, decoracion, Vector3.zero, 0.95f, 8);
        float h = s.bounds.size.y * 0.95f;
        r.transform.position = new Vector3(x, ySuelo + h / 2 - 0.15f, 0);
        TextoMundo(r.transform, texto, new Vector3(0, 0.28f, 0), 22, new Vector2(135, 75), new Color(1f, 0.95f, 0.8f), 9);
    }

    static readonly float[] ObjetosEnSuelo = { 0f, 2.5f, 6.5f, 8.8f, 17.2f, 19f, 25f, 35.5f, 50.5f, 55f, 76f, 91f };

    static bool CercaDeObjeto(float x)
    {
        foreach (float o in ObjetosEnSuelo) if (Mathf.Abs(x - o) < 1.1f) return true;
        return false;
    }

    static void Decorar()
    {
        var rnd = new System.Random(5);
        string[] plantas = { "plat_pasto_a", "plat_pasto_b", "plat_pasto_c", "plat_flores_rosas", "plat_flores_azules", "plat_arbusto_rojo", "plat_arbusto_azul", "plat_hongos_luz_a", "plat_hongos_luz_b" };
        var tramos = new (float x0, float x1, float y)[] { (-7, 19, 0), (24.5f, 43, 0), (49.5f, 69, 1), (75, 92, 0) };
        foreach (var t in tramos)
        {
            for (float x = t.x0; x < t.x1; x += 1.2f + (float)rnd.NextDouble() * 1.6f)
            {
                string nombre = plantas[rnd.Next(plantas.Length)];
                var s = S("Sprites/Plataformas/" + nombre);
                // Adelante de Lumi solo pasto bajo, y nunca junto al inicio ni junto a flores y brotes
                bool delante = rnd.NextDouble() < 0.3 && nombre.Contains("pasto") && Mathf.Abs(x) > 2.5f;
                if (CercaDeObjeto(x)) continue;
                float esc = 0.6f + (float)rnd.NextDouble() * 0.35f;
                var r = Dibujo(nombre, s, decoracion, Vector3.zero, esc, delante ? 25 : 9, rnd.NextDouble() < 0.5);
                r.transform.position = new Vector3(x, t.y + s.bounds.size.y * esc * 0.45f - 0.05f, 0);
                if (delante) r.color = new Color(0.75f, 0.75f, 0.85f);
                if (nombre.Contains("hongos_luz")) LuzPunto(r.transform, Vector3.zero, 1.4f, 0.6f, new Color(0.5f, 1f, 0.9f));
            }
        }
        // Enredaderas que cuelgan de las plataformas altas
        foreach (var (x, y) in new[] { (22.5f, 4.4f), (61.5f, 5.8f), (83.8f, 2.8f) })
        {
            var s = S("Sprites/Plataformas/plat_enredadera_b");
            var r = Dibujo("Enredadera", s, decoracion, Vector3.zero, 0.8f, 11);
            r.transform.position = new Vector3(x + 0.6f, y - s.bounds.size.y * 0.4f, 0);
        }
    }

    // ======================================================================================
    // Nivel 2: La Plaga (zona de fuego)
    // ======================================================================================

    static void ConstruirNivel2()
    {
        NuevaEscena();
        var cam = Camara(new Color(0.08f, 0.06f, 0.12f));
        cam.transform.position = new Vector3(0, 4.2f, -10);
        LuzGlobal(0.75f, new Color(0.85f, 0.8f, 0.95f));
        ObjetoEfectos();
        SistemaEventos();

        mundo = new GameObject("Mundo").transform;
        decoracion = new GameObject("Decoracion").transform;
        var fondo = Fondo("Fondo", FondoNivel(2), 12.5f, new Vector3(0, 4.2f, 0), 1, 0, -100);
        if (FondoNivel(2) == S("Fondos/fondo_nivel1"))
            foreach (var r in fondo.GetComponentsInChildren<SpriteRenderer>()) r.color = new Color(0.62f, 0.55f, 0.72f);
        // Esporas grises que caen en el ambiente
        Particulas("Esporas en el aire", null, new Vector3(0, 10f, 0), new Color(0.6f, 0.55f, 0.7f, 0.7f), new Color(0.45f, 0.4f, 0.5f, 0.6f), 7f, 0.4f, 0.14f, 0.05f, 6, 1, 3, new Vector3(22, 1, 1));

        Suelo(-12f, 12f, 0f);
        Pared(-10.4f); Pared(10.4f);
        Plataforma("Tronco izquierdo", "plat_tronco_a", -5.5f, 2.9f, 0.21f);
        Plataforma("Tronco derecho", "plat_tronco_c", 5.5f, 2.9f, 0.20f);
        Plataforma("Roca central", "plat_roca_a", 0f, 5.2f, 0.05f);
        DecorarTramo(-9.5f, 9.5f, 0f, 9);

        // Plataformas por donde patrullan las orugas (posición = superficie, escala X = ancho del recorrido)
        var patrullas = new[] { Patrulla(-5.5f, 2.9f, 1.8f), Patrulla(5.5f, 2.9f, 1.8f), Patrulla(0f, 5.2f, 1.6f), Patrulla(0f, 0f, 14f) };

        var lumi = CrearLumi(new Vector3(0, 0.05f, 0));
        var mira = Dibujo("Mira", S("UI/mira"), null, Vector3.zero, 0.8f, 60);
        var lanzador = lumi.gameObject.AddComponent<LanzadorSemillas>();
        lanzador.lumi = lumi;
        lanzador.mira = mira.transform;
        lanzador.prefabSemilla = PlantillaSemilla();

        var nivel = new GameObject("ControladorNivel").AddComponent<ControladorNivel>();
        nivel.numeroNivel = 2;
        nivel.nombreNivel = "La Plaga";
        nivel.lumi = lumi;
        nivel.musica = Tema.Plaga;
        var plaga = nivel.gameObject.AddComponent<Nivel2Plaga>();
        plaga.nivel = nivel;
        plaga.lanzador = lanzador;
        plaga.patrullas = patrullas;
        plaga.alturaAparicion = 8.4f; plaga.limiteIzq = -9.3f; plaga.limiteDer = 9.3f; plaga.ySuelo = 0f;
        plaga.prefabEspora = PlantillaObjetivo("Espora", "obj_espora", Comportamiento.CaerZigzag, 0.6f, 0.55f);
        plaga.prefabOruga = PlantillaObjetivo("Oruga", "obj_oruga", Comportamiento.Patrullar, 0.6f, 0f);
        plaga.prefabHongo = PlantillaObjetivo("Hongo", "obj_hongo", Comportamiento.Saltar, 0.55f, 0f);

        // ---------- Interfaz ----------
        var canvas = UIFabrica.Canvas("UI");
        var t = canvas.transform;
        var c = new Vector2(0.5f, 0.5f);
        var hud = UIFabrica.Imagen("HUD", t, UIFabrica.SpritePanel, Color.white, new Vector2(0, 1), new Vector2(24, -24), new Vector2(420, 210), true);
        UIFabrica.Imagen("Icono semilla", hud.transform, S("Sprites/Objetos/obj_semilla_luz"), Color.white, new Vector2(0, 1), new Vector2(26, -16), new Vector2(56, 72));
        plaga.textoMunicion = UIFabrica.Texto("Municion", hud.transform, "x 32", 50, UIFabrica.ColorDorado, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(96, -14), new Vector2(200, 76));
        UIFabrica.Texto("Etiqueta municion", hud.transform, "semillas", 24, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(250, -38), new Vector2(160, 40));
        plaga.vidas = 5;
        plaga.hojas = new Image[5];
        for (int i = 0; i < 5; i++)
            plaga.hojas[i] = UIFabrica.Imagen("Hoja " + (i + 1), hud.transform, S("Sprites/Objetos/obj_hoja_vida"), Color.white, new Vector2(0, 1), new Vector2(26 + i * 62, -98), new Vector2(54, 54));
        nivel.textoPuntaje = UIFabrica.Texto("Puntaje", hud.transform, "Puntaje: 0", 32, UIFabrica.ColorDorado, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(26, -160), new Vector2(380, 44));
        nivel.textoTiempo = UIFabrica.Texto("Tiempo", t, "0:00", 44, UIFabrica.ColorTexto, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(-150, -40), new Vector2(200, 70));

        var mision = UIFabrica.Imagen("Consigna", t, UIFabrica.SpritePanel, Color.white, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(940, 170), true);
        plaga.textoOleada = UIFabrica.Texto("Oleada", mision.transform, "Nivel 2 · La Plaga", 28, UIFabrica.ColorDorado, TextAnchor.MiddleCenter, c, new Vector2(0, 50), new Vector2(900, 40));
        plaga.textoConsigna = UIFabrica.Texto("Consigna", mision.transform, "", 40, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 2), new Vector2(900, 56));
        plaga.textoAciertos = UIFabrica.Texto("Aciertos", mision.transform, "", 30, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleCenter, c, new Vector2(0, -50), new Vector2(900, 40));

        // Recarga educativa: aparece al fallar, con la pista correcta
        var rec = UIFabrica.Imagen("PanelRecarga", t, UIFabrica.SpriteDialogo, new Color(1f, 0.92f, 0.88f, 0.97f), new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(1100, 190), true);
        UIFabrica.Texto("Titulo", rec.transform, "¡Ese no era! Recargando semillas…", 34, new Color(0.65f, 0.15f, 0.15f), TextAnchor.MiddleCenter, c, new Vector2(0, 62), new Vector2(1040, 46), false);
        plaga.textoPista = UIFabrica.Texto("Pista", rec.transform, "", 30, new Color(0.2f, 0.12f, 0.1f), TextAnchor.MiddleCenter, c, new Vector2(0, 2), new Vector2(1040, 80), false);
        var fondoBarra = UIFabrica.Imagen("Fondo barra", rec.transform, UIFabrica.SpriteBlanco, new Color(0.3f, 0.2f, 0.2f), c, new Vector2(0, -66), new Vector2(900, 18));
        var barra = UIFabrica.Imagen("Barra", fondoBarra.transform, UIFabrica.SpriteBlanco, new Color(1f, 0.75f, 0.3f), c, Vector2.zero, new Vector2(900, 18));
        barra.type = Image.Type.Filled; barra.fillMethod = Image.FillMethod.Horizontal; barra.fillAmount = 0;
        plaga.barraRecarga = barra;
        plaga.panelRecarga = rec.gameObject;

        // Aviso grande al superar una oleada
        var aviso = UIFabrica.Imagen("Aviso oleada", t, UIFabrica.SpritePanel, Color.white, c, new Vector2(0, 80), new Vector2(760, 150), true);
        plaga.textoAvisoOleada = UIFabrica.Texto("Texto", aviso.transform, "", 64, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(720, 120));
        plaga.avisoOleada = aviso.gameObject;

        plaga.spriteEspora = S("Sprites/Objetos/obj_espora");
        plaga.spriteOruga = S("Sprites/Objetos/obj_oruga");
        plaga.spriteHongo = S("Sprites/Objetos/obj_hongo");
        plaga.pantallaOleada = PantallaOleada(t);
        plaga.pantallaExplicacion = PantallaExplicacion(t);
        plaga.pantallaComoJugar = ComoJugarNivel2(t, out plaga.demo);
        PanelesNivel(t, nivel, "A/D caminar · Espacio saltar · Mouse apuntar · Clic lanzar");
        Guardar("Nivel2");
    }


    /// <summary>Ventana base de las pantallas modales: título, botón y el componente PantallaModal.</summary>
    static (PantallaModal p, RectTransform v) Modal(Transform t, string nombre, Vector2 tam)
    {
        var c = new Vector2(0.5f, 0.5f);
        var v = UIFabrica.Ventana(nombre, t, tam, out var raiz);
        var p = raiz.AddComponent<PantallaModal>();
        p.raiz = raiz;
        p.titulo = UIFabrica.Texto("Titulo", v, "", 58, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, tam.y / 2 - 70), new Vector2(tam.x - 80, 80));
        p.boton = UIFabrica.Boton("Boton", v, "", c, new Vector2(0, -tam.y / 2 + 75), new Vector2(560, 92), 40);
        p.textoBoton = p.boton.GetComponentInChildren<Text>();
        return (p, v);
    }

    /// <summary>Nivel 2 · Cómo se juega: demostración animada a la izquierda y tabla de figuras por color a la derecha.</summary>
    static PantallaModal ComoJugarNivel2(Transform t, out DemoAnimada demo)
    {
        var c = new Vector2(0.5f, 0.5f);
        var (p, v) = Modal(t, "PantallaComoJugar", new Vector2(1560, 900));

        // Demostración animada (como un video corto, en bucle)
        var area = UIFabrica.Imagen("Demo", v, UIFabrica.SpriteBlanco, new Color(0.06f, 0.05f, 0.12f, 0.9f), c, new Vector2(-420, 10), new Vector2(600, 560));
        var art = (RectTransform)area.transform;
        demo = area.gameObject.AddComponent<DemoAnimada>();
        demo.area = art;
        UIFabrica.Texto("Rotulo", art, "Así se juega", 26, new Color(1, 1, 1, 0.6f), TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(14, -8), new Vector2(300, 40));
        demo.esporaSi = UIFabrica.Imagen("Espora si", art, S("Sprites/Objetos/obj_espora"), Color.white, c, Vector2.zero, new Vector2(84, 84));
        demo.esporaNo = UIFabrica.Imagen("Espora no", art, S("Sprites/Objetos/obj_espora"), Color.white, c, Vector2.zero, new Vector2(84, 84));
        demo.etiquetaSi = UIFabrica.Texto("Etiqueta si", art, "", 26, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(200, 34));
        demo.etiquetaNo = UIFabrica.Texto("Etiqueta no", art, "", 26, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(200, 34));
        demo.marcaNo = UIFabrica.Texto("Marca no", art, "¡Déjala pasar!", 26, new Color(1f, 0.55f, 0.55f), TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(240, 34));
        demo.lumi = UIFabrica.Imagen("Lumi", art, S("Sprites/Lumi/lumi_lanzar_01"), Color.white, c, Vector2.zero, new Vector2(120, 104));
        demo.semilla = UIFabrica.Imagen("Semilla", art, S("Sprites/Objetos/obj_semilla_luz"), Color.white, c, Vector2.zero, new Vector2(30, 38));
        demo.mira = UIFabrica.Imagen("Mira", art, S("UI/mira"), Color.white, c, Vector2.zero, new Vector2(70, 70));
        demo.puntos = UIFabrica.Texto("Puntos", art, "+50", 36, UIFabrica.ColorDorado, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(120, 44));
        UIFabrica.Texto("Controles", v, "Mouse: apuntar · Clic: lanzar · A/D: caminar · Espacio: saltar", 24, new Color(1, 1, 1, 0.7f), TextAnchor.MiddleCenter, c, new Vector2(-420, -300), new Vector2(620, 40));

        // Tabla: cada color es un grupo y cada figura es siempre el mismo concepto
        string[] tipos = { "obj_espora", "obj_oruga", "obj_hongo" };
        var filas = new[] { Faccion.Entra, Faccion.Produce, Faccion.Contamina };
        for (int f = 0; f < 3; f++)
        {
            float y = 230 - f * 190;
            var col = Nivel2Plaga.ColorDe(filas[f]);
            string hex = ColorUtility.ToHtmlStringRGB(col);
            UIFabrica.Texto("Grupo " + f, v, $"<color=#{hex}>{Nivel2Plaga.ColorNombre(filas[f])}</color> · {Nivel2Plaga.Significado(filas[f])}", 28, UIFabrica.ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(330, y), new Vector2(700, 40));
            for (int i = 0; i < 3; i++)
            {
                var fig = System.Array.Find(Nivel2Plaga.Figuras, x => x.faccion == filas[f] && (int)x.tipo == i);
                float x0 = 90 + i * 210;
                UIFabrica.Imagen($"Figura {f}{i}", v, S("Sprites/Objetos/" + tipos[i]), col, c, new Vector2(x0, y - 70), new Vector2(84, 84));
                UIFabrica.Texto($"Nombre {f}{i}", v, fig.concepto, 26, UIFabrica.ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(x0 + 110, y - 70), new Vector2(120, 40));
            }
        }
        UIFabrica.Texto("Puntos", v, "Color de la oleada: <color=#9BFF7A>+50</color>   ·   Otro color: <color=#FF7A7A>-20</color> y recargas", 26, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(330, -330), new Vector2(720, 40));
        return p;
    }

    /// <summary>Pantalla corta antes de cada oleada: el color y sus tres figuras.</summary>
    static PantallaModal PantallaOleada(Transform t)
    {
        var c = new Vector2(0.5f, 0.5f);
        var (p, v) = Modal(t, "PantallaOleada", new Vector2(1100, 620));
        p.texto = UIFabrica.Texto("Texto", v, "", 34, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(0, 150), new Vector2(1000, 60));
        p.iconos = new Image[3];
        p.nombres = new Text[3];
        for (int i = 0; i < 3; i++)
        {
            p.iconos[i] = UIFabrica.Imagen("Figura " + i, v, S("Sprites/Objetos/obj_espora"), Color.white, c, new Vector2(-300 + i * 300, 20), new Vector2(130, 130));
            p.nombres[i] = UIFabrica.Texto("Nombre " + i, v, "", 34, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(-300 + i * 300, -80), new Vector2(260, 50));
        }
        return p;
    }

    /// <summary>Explicación del Abuelo Ceiba al terminar cada oleada.</summary>
    static PantallaModal PantallaExplicacion(Transform t)
    {
        var c = new Vector2(0.5f, 0.5f);
        var (p, v) = Modal(t, "PantallaExplicacion", new Vector2(1500, 800));
        var marco = UIFabrica.Imagen("Marco retrato", v, UIFabrica.SpriteDialogo, new Color(0.45f, 0.3f, 0.2f), c, new Vector2(-560, 40), new Vector2(260, 320), true);
        UIFabrica.Imagen("Retrato", marco.transform, S("Sprites/Ceiba/ceiba_retrato"), Color.white, c, Vector2.zero, new Vector2(230, 290));
        p.texto = UIFabrica.Texto("Texto", v, "", 32, UIFabrica.ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(140, 30), new Vector2(1060, 520));
        return p;
    }

    /// <summary>Usa el fondo de Flow del nivel si ya existe; si no, el del Nivel 1 (teñido).</summary>
    static Sprite FondoNivel(int n)
    {
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(Arte + $"Fondos/fondo_nivel{n}.png");
        return s != null ? s : S("Fondos/fondo_nivel1");
    }

    static Transform Patrulla(float x, float y, float ancho)
    {
        var p = new GameObject("Patrulla").transform;
        p.SetParent(mundo, false);
        p.position = new Vector3(x, y, 0);
        p.localScale = new Vector3(ancho, 1, 1);
        return p;
    }

    static Proyectil PlantillaSemilla()
    {
        var go = new GameObject("Plantilla semilla de luz");
        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true; col.radius = 0.28f;
        Dibujo("Sprite", S("Sprites/Objetos/obj_semilla_luz"), go.transform, new Vector3(0, -0.2f, 0), 0.28f, 40);
        LuzPunto(go.transform, Vector3.zero, 1.6f, 1f, new Color(1f, 0.9f, 0.5f));
        Particulas("Estela", go.transform, Vector3.zero, new Color(1f, 0.9f, 0.5f), new Color(0.7f, 1f, 0.5f), 0.4f, 0.2f, 0.14f, 0f, 30, 0.05f, 39);
        var p = go.AddComponent<Proyectil>();
        go.SetActive(false);
        return p;
    }

    static Objetivo PlantillaObjetivo(string nombre, string sprite, Comportamiento comp, float escala, float bajarSprite)
    {
        var go = new GameObject("Plantilla " + nombre);
        var s = S("Sprites/Objetos/" + sprite);
        var r = Dibujo("Sprite", s, go.transform, new Vector3(0, -bajarSprite, 0), escala, 16);
        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = Mathf.Max(s.bounds.size.x, s.bounds.size.y) * escala * 0.42f;
        col.offset = new Vector2(0, s.bounds.size.y * escala * 0.5f - bajarSprite);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Sin letrero: el color y la figura ya dicen qué es (se enseña en la pantalla "Cómo se juega")
        var o = go.AddComponent<Objetivo>();
        o.render = r;
        o.comportamiento = comp;
        go.SetActive(false);
        return o;
    }

    static void DecorarTramo(float x0, float x1, float y, int semilla)
    {
        var rnd = new System.Random(semilla);
        string[] plantas = { "plat_pasto_a", "plat_pasto_b", "plat_pasto_c", "plat_arbusto_azul", "plat_hongos_luz_a" };
        for (float x = x0; x < x1; x += 1.6f + (float)rnd.NextDouble() * 1.8f)
        {
            if (Mathf.Abs(x) < 1.2f) continue;
            var s = S("Sprites/Plataformas/" + plantas[rnd.Next(plantas.Length)]);
            float esc = 0.6f + (float)rnd.NextDouble() * 0.3f;
            var r = Dibujo(s.name, s, decoracion, Vector3.zero, esc, 9, rnd.NextDouble() < 0.5);
            r.transform.position = new Vector3(x, y + s.bounds.size.y * esc * 0.45f - 0.05f, 0);
            r.color = new Color(0.75f, 0.72f, 0.8f);
        }
    }

    // ======================================================================================
    // Nivel 3: El Corazón de la Ceiba (puzzle)
    // ======================================================================================

    // Datos de cada raíz del Nivel 3: camino (columna, fila, lado de entrada, lado de salida) y piezas
    // Lados: 0 arriba, 1 derecha, 2 abajo, 3 izquierda. Las piezas: (paso, texto, curva, explicación si es distractor)
    class DatosRaiz
    {
        public string nombre, explicacion;
        public string[] pistas;
        public (int col, int fila, int ent, int sal)[] ruta;
        public (int paso, string texto, bool curva, string expl)[] piezas;
    }

    static readonly DatosRaiz[] Raices =
    {
        new DatosRaiz {
            nombre = "La raíz del agua",
            explicacion = "El agua y los minerales entran por la raíz. Después suben por el tallo, dentro de unos tubitos llamados XILEMA, y llegan hasta las hojas.\n\nSin esa agua, la hoja no podría hacer la fotosíntesis.",
            pistas = new[] { "", "Todo empieza abajo: primero la raíz absorbe el agua del suelo.", "Cuando la raíz ya tiene el agua, esta sube por el tallo.", "Al final del tallo, el agua llega a las hojas." },
            ruta = new[] { (0, 0, 3, 1), (1, 0, 3, 0), (1, 1, 2, 0) },
            piezas = new[] {
                (1, "La raíz absorbe agua", false, ""),
                (2, "El agua sube por el tallo", true, ""),
                (3, "El agua llega a las hojas", false, ""),
                (0, "El agua baja de la hoja", true, "en la planta el agua SUBE desde la raíz hasta la hoja."),
                (0, "La raíz absorbe humo", false, "la raíz absorbe agua y minerales del suelo, nunca humo."),
            } },
        new DatosRaiz {
            nombre = "La raíz de la luz",
            explicacion = "En la hoja, la CLOROFILA atrapa la luz del sol. Esa energía une el agua con el CO2 y así se forma la GLUCOSA, el alimento de la planta.\n\nLo que sobra, el OXÍGENO, sale al aire.",
            pistas = new[] { "", "Primero hace falta energía: la clorofila capta la luz.", "Con esa energía, la hoja une el agua con el CO2.", "De esa unión se forma la glucosa.", "Al final sale lo que sobra: el oxígeno." },
            ruta = new[] { (0, 2, 3, 1), (1, 2, 3, 2), (1, 1, 0, 1), (2, 1, 3, 2) },
            piezas = new[] {
                (1, "La clorofila capta la luz", false, ""),
                (2, "La luz une agua y CO2", true, ""),
                (3, "Se forma la glucosa", true, ""),
                (4, "Sale oxígeno al aire", true, ""),
                (0, "La hoja absorbe oxígeno", false, "en la fotosíntesis el oxígeno SALE de la hoja; lo que entra es el CO2."),
            } },
        new DatosRaiz {
            nombre = "La raíz de la vida",
            explicacion = "La glucosa viaja por otros tubitos llamados FLOEMA y llega a toda la planta.\n\nCon esa energía la planta crece, florece y da frutos con semillas, de las que nacen plantas nuevas.",
            pistas = new[] { "", "Primero, la glucosa recién hecha entra a la savia.", "La savia la reparte por el floema a toda la planta.", "Con esa energía, la planta crece.", "Cuando ya creció, florece y da semillas." },
            ruta = new[] { (0, 1, 3, 0), (0, 2, 2, 1), (1, 2, 3, 1), (2, 2, 3, 2) },
            piezas = new[] {
                (1, "La glucosa entra a la savia", true, ""),
                (2, "El floema la reparte", true, ""),
                (3, "La planta crece", false, ""),
                (4, "Florece y da semillas", true, ""),
                (0, "La glucosa sale al aire", false, "lo que sale al aire es el oxígeno; la glucosa se queda dentro de la planta."),
                (0, "La flor capta luz de noche", true, "de noche no hay luz, y la luz la capta la clorofila de las hojas."),
            } },
    };

    static void ConstruirNivel3()
    {
        NuevaEscena();
        Camara(new Color(0.08f, 0.05f, 0.04f));
        LuzGlobal(0.8f, new Color(1f, 0.9f, 0.8f));
        ObjetoEfectos();
        SistemaEventos();
        var fondo = Fondo("Fondo", FondoNivel(3), 12.5f, new Vector3(0, 2.5f, 0), 1, 0, -100);
        if (FondoNivel(3) == S("Fondos/fondo_nivel1"))
            foreach (var r in fondo.GetComponentsInChildren<SpriteRenderer>()) r.color = new Color(0.75f, 0.55f, 0.4f);
        Particulas("Luz flotando", null, new Vector3(0, 2.5f, 0), new Color(1f, 0.85f, 0.45f), new Color(0.7f, 1f, 0.5f), 5f, 0.3f, 0.14f, -0.03f, 8, 1, 3, new Vector3(20, 11, 1));

        var nivel = new GameObject("ControladorNivel").AddComponent<ControladorNivel>();
        nivel.numeroNivel = 3;
        nivel.nombreNivel = "El Corazón de la Ceiba";
        nivel.musica = Tema.Corazon;
        var puzzle = nivel.gameObject.AddComponent<Nivel3Puzzle>();
        puzzle.nivel = nivel;

        var canvas = UIFabrica.Canvas("UI");
        var t = canvas.transform;
        var c = new Vector2(0.5f, 0.5f);

        // HUD: puntaje e intentos (sin reloj: este nivel no presiona con el tiempo)
        var hud = UIFabrica.Imagen("HUD", t, UIFabrica.SpritePanel, Color.white, new Vector2(0, 1), new Vector2(24, -24), new Vector2(380, 130), true);
        nivel.textoPuntaje = UIFabrica.Texto("Puntaje", hud.transform, "Puntaje: 0", 32, UIFabrica.ColorDorado, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(26, -14), new Vector2(340, 46));
        puzzle.textoIntentos = UIFabrica.Texto("Intentos", hud.transform, "Intentos: 0", 32, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(26, -70), new Vector2(340, 46));

        var mision = UIFabrica.Imagen("Mision", t, UIFabrica.SpritePanel, Color.white, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(940, 170), true);
        UIFabrica.Texto("Numero", mision.transform, "Nivel 3 · El Corazón de la Ceiba", 28, UIFabrica.ColorDorado, TextAnchor.MiddleCenter, c, new Vector2(0, 50), new Vector2(900, 40));
        puzzle.textoRaiz = UIFabrica.Texto("Raiz", mision.transform, "", 40, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 2), new Vector2(900, 56));
        UIFabrica.Texto("Ayuda", mision.transform, "Ordena los pasos de la raíz (A) a la flor (B) · sin tiempo límite", 26, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleCenter, c, new Vector2(0, -50), new Vector2(900, 40));

        var ayudaBandeja = UIFabrica.Texto("Ayuda bandeja", t, "Arrastra para mover o intercambiar · Clic derecho o R para girar", 26, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(470, 57), new Vector2(900, 40));
        puzzle.raices = new Nivel3Puzzle.Raiz[Raices.Length];
        for (int i = 0; i < Raices.Length; i++) puzzle.raices[i] = TableroRaiz(t, puzzle, Raices[i], i);

        // Flor del corazón: aparece al despertar las tres raíces
        var brillo = UIFabrica.Imagen("Brillo corazon", t, S("UI/particula"), new Color(1, 1, 0.7f, 0), c, new Vector2(0, -120), new Vector2(700, 700));
        puzzle.brilloCorazon = brillo;
        var florC = UIFabrica.Imagen("Flor del corazon", t, S("Sprites/Objetos/obj_flor_meta"), Color.white, c, new Vector2(0, -120), new Vector2(420, 420));
        puzzle.florCorazon = (RectTransform)florC.transform;

        puzzle.botonEnviar = UIFabrica.Boton("Enviar savia", t, "Enviar savia", c, new Vector2(470, -462), new Vector2(460, 92), 44);
        puzzle.ocultarAlFinal = new[] { puzzle.botonEnviar.gameObject, ayudaBandeja.gameObject };
        puzzle.dialogo = DialogoNivel(t);
        puzzle.pantallaExplicacion = PantallaExplicacion(t);
        puzzle.pantallaComoJugar = ComoJugarNivel3(t);
        PanelesNivel(t, nivel, "Arrastrar: mover · Clic derecho o R: girar · Enviar savia: probar");
        Guardar("Nivel3");
    }

    /// <summary>Tablero de una raíz: casillas del camino, uniones, A y B, bandeja y sus piezas.</summary>
    static Nivel3Puzzle.Raiz TableroRaiz(Transform t, Nivel3Puzzle puzzle, DatosRaiz d, int indice)
    {
        var c = new Vector2(0.5f, 0.5f);
        const float celda = 190, paso = 202;
        var raizGO = UIFabrica.Rect("Raiz " + (indice + 1), t, c, Vector2.zero, new Vector2(1920, 1080));
        var datos = new Nivel3Puzzle.Raiz { nombre = d.nombre, explicacion = d.explicacion.Replace("\\n", "\n"), pistas = d.pistas, raiz = raizGO.gameObject };

        var tablero = UIFabrica.Rect("Tablero", raizGO, c, new Vector2(-440, -205), new Vector2(paso * 3, paso * 3));
        UIFabrica.Imagen("Corteza", tablero, UIFabrica.SpritePanel, new Color(0.35f, 0.24f, 0.16f, 0.85f), c, Vector2.zero, new Vector2(paso * 3 + 40, paso * 3 + 40), true);
        Vector2 Pos(int col, int fila) => new Vector2((col - 1) * paso, (fila - 1) * paso);
        Vector2Int Vecino(int col, int fila, int lado) => lado == 0 ? new Vector2Int(col, fila + 1) : lado == 1 ? new Vector2Int(col + 1, fila) : lado == 2 ? new Vector2Int(col, fila - 1) : new Vector2Int(col - 1, fila);

        var ruta = d.ruta;
        var a = Vecino(ruta[0].col, ruta[0].fila, ruta[0].ent);
        var b = Vecino(ruta[ruta.Length - 1].col, ruta[ruta.Length - 1].fila, ruta[ruta.Length - 1].sal);
        datos.camino = new RanuraRaiz[ruta.Length];
        for (int fila = 0; fila < 3; fila++)
            for (int col = 0; col < 3; col++)
            {
                int i = System.Array.FindIndex(ruta, r => r.col == col && r.fila == fila);
                if (i >= 0) { datos.camino[i] = Ranura($"Tramo {i + 1}", tablero, Pos(col, fila), celda, true, i + 1, ruta[i].ent, ruta[i].sal); continue; }
                if (new Vector2Int(col, fila) == b) continue;   // Ahí va la flor
                UIFabrica.Imagen($"Corteza {col},{fila}", tablero, S("UI/pieza"), new Color(0.45f, 0.38f, 0.32f, 0.9f), c, Pos(col, fila), new Vector2(celda, celda));
            }

        var uniones = new System.Collections.Generic.List<Image>();
        void Union(Vector2 p1, Vector2 p2, float m1, float m2)
        {
            bool horizontal = Mathf.Abs(p1.x - p2.x) > Mathf.Abs(p1.y - p2.y);
            float largo = (horizontal ? Mathf.Abs(p1.x - p2.x) : Mathf.Abs(p1.y - p2.y)) - m1 - m2 + 16;
            var dir = horizontal ? new Vector2(Mathf.Sign(p2.x - p1.x), 0) : new Vector2(0, Mathf.Sign(p2.y - p1.y));
            var medio = p1 + dir * (m1 - 8 + largo / 2);
            uniones.Add(UIFabrica.Imagen("Union", tablero, UIFabrica.SpriteBlanco, Color.white, c, medio, horizontal ? new Vector2(largo, 34) : new Vector2(34, largo)));
        }
        Vector2 posA = Pos(a.x, a.y), posB = Pos(b.x, b.y);
        Union(posA, Pos(ruta[0].col, ruta[0].fila), 75, celda / 2);
        for (int i = 0; i < ruta.Length - 1; i++) Union(Pos(ruta[i].col, ruta[i].fila), Pos(ruta[i + 1].col, ruta[i + 1].fila), celda / 2, celda / 2);
        Union(Pos(ruta[ruta.Length - 1].col, ruta[ruta.Length - 1].fila), posB, celda / 2, 80);
        datos.uniones = uniones.ToArray();

        var marcaA = UIFabrica.Imagen("A raiz", tablero, S("UI/ranura"), new Color(0.6f, 0.9f, 1f), c, posA, new Vector2(150, 150));
        UIFabrica.Texto("Letra", marcaA.transform, "A\nRaíz", 34, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(150, 150));
        // Lumi junto a la raíz A (arriba de la marca, o abajo si la A está en la fila de arriba)
        if (a.x < 0) UIFabrica.Imagen("Lumi", tablero, S("Sprites/Lumi/lumi_reposo_00"), Color.white, c, posA + new Vector2(0, a.y < 2 ? 160 : -160), new Vector2(150, 130));
        var flor = UIFabrica.Imagen("B flor", tablero, S("Sprites/Objetos/obj_flor_meta"), Color.white, c, posB, new Vector2(160, 160));
        UIFabrica.Texto("Letra", flor.transform, "B", 40, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(0, -95), new Vector2(150, 50));
        datos.flor = (RectTransform)flor.transform;

        // Bandeja: 3 x 2 casillas con las piezas revueltas
        var bandeja = UIFabrica.Rect("Bandeja", raizGO, c, new Vector2(470, -175), new Vector2(paso * 3, paso * 2));
        UIFabrica.Imagen("Fondo", bandeja, UIFabrica.SpritePanel, new Color(1, 1, 1, 0.9f), c, Vector2.zero, new Vector2(paso * 3 + 30, paso * 2 + 30), true);
        datos.bandeja = new RanuraRaiz[6];
        for (int i = 0; i < 6; i++)
            datos.bandeja[i] = Ranura($"Bandeja {i + 1}", bandeja, new Vector2((i % 3 - 1) * paso, (i < 3 ? 0.5f : -0.5f) * paso), celda, false, 0, 0, 0);
        datos.piezas = new PiezaRaiz[d.piezas.Length];
        for (int i = 0; i < d.piezas.Length; i++)
            datos.piezas[i] = Pieza(puzzle, datos.bandeja[i], celda, d.piezas[i].paso, d.piezas[i].texto, d.piezas[i].curva, d.piezas[i].expl);
        return datos;
    }

    /// <summary>Nivel 3 · Cómo se juega: demostración animada de arrastrar, girar y enviar la savia.</summary>
    static PantallaModal ComoJugarNivel3(Transform t)
    {
        var c = new Vector2(0.5f, 0.5f);
        var (p, v) = Modal(t, "PantallaComoJugar", new Vector2(1500, 860));
        var area = UIFabrica.Imagen("Demo", v, UIFabrica.SpriteBlanco, new Color(0.1f, 0.07f, 0.05f, 0.9f), c, new Vector2(-300, 20), new Vector2(760, 520));
        var art = (RectTransform)area.transform;
        var d = area.gameObject.AddComponent<DemoPuzzle>();
        d.posCasilla = new Vector2(-120, 40);
        d.posBandeja = new Vector2(220, 40);
        UIFabrica.Imagen("A", art, S("UI/ranura"), new Color(0.6f, 0.9f, 1f), c, new Vector2(-300, 40), new Vector2(110, 110));
        UIFabrica.Texto("Letra A", art, "A", 34, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(-300, 40), new Vector2(110, 110));
        d.union = UIFabrica.Imagen("Union", art, UIFabrica.SpriteBlanco, new Color(0.45f, 0.3f, 0.2f), c, new Vector2(-222, 40), new Vector2(46, 30));
        d.marco = UIFabrica.Imagen("Casilla", art, S("UI/ranura"), new Color(0.75f, 0.6f, 0.4f, 0.95f), c, d.posCasilla, new Vector2(170, 170));
        var pieza = UIFabrica.Rect("Pieza", art, c, d.posBandeja, new Vector2(160, 160), typeof(Image));
        pieza.GetComponent<Image>().sprite = S("UI/pieza");
        d.imagenConducto = UIFabrica.Imagen("Conducto", pieza, S("UI/conducto_recto"), new Color(0.9f, 0.68f, 0.42f), c, Vector2.zero, new Vector2(160, 160));
        d.conducto = (RectTransform)d.imagenConducto.transform;
        var placa = UIFabrica.Imagen("Placa", pieza, UIFabrica.SpriteDialogo, new Color(1, 1, 1, 0.9f), c, Vector2.zero, new Vector2(118, 70), true);
        UIFabrica.Texto("Texto", placa.transform, "La raíz absorbe agua", 18, new Color(0.2f, 0.12f, 0.08f), TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(110, 64), false);
        d.pieza = pieza;
        var boton = UIFabrica.Imagen("Boton", art, UIFabrica.SpriteBoton, Color.white, c, new Vector2(160, -170), new Vector2(300, 70), true);
        UIFabrica.Texto("Texto", boton.transform, "Enviar savia", 30, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(300, 70));
        d.boton = (RectTransform)boton.transform;
        d.cursor = (RectTransform)UIFabrica.Imagen("Cursor", art, S("UI/cursor"), Color.white, c, Vector2.zero, new Vector2(48, 48)).transform;
        d.rotulo = UIFabrica.Texto("Rotulo", art, "", 28, UIFabrica.ColorDorado, TextAnchor.MiddleCenter, c, new Vector2(0, 215), new Vector2(740, 50));

        UIFabrica.Texto("Explicacion", v,
            "Dentro del tronco hay <color=#9BFF7A>3 raíces</color> revueltas. En cada una, acomoda los pasos en orden para que la savia de luz llegue de la raíz <b>A</b> a la flor <b>B</b>.\n\n" +
            "• <b>Arrastra</b> para mover o intercambiar piezas.\n• <b>Clic derecho</b> o <b>R</b> para girar.\n• <b>Enviar savia</b> para probar tu camino.\n\n" +
            "Cuidado: hay piezas que <color=#FF7A7A>no son parte del proceso</color>.\nNo hay tiempo límite: piensa con calma.",
            28, UIFabrica.ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(450, 20), new Vector2(560, 560));
        return p;
    }

    static RanuraRaiz Ranura(string nombre, Transform padre, Vector2 pos, float tam, bool enCamino, int pasoEsperado, int entrada, int salida)
    {
        var img = UIFabrica.Imagen(nombre, padre, S("UI/ranura"), Color.white, new Vector2(0.5f, 0.5f), pos, new Vector2(tam, tam));
        img.raycastTarget = true;
        var r = img.gameObject.AddComponent<RanuraRaiz>();
        r.enCamino = enCamino; r.pasoEsperado = pasoEsperado; r.entrada = entrada; r.salida = salida;
        r.marco = img;
        r.colorNormal = enCamino ? new Color(0.75f, 0.6f, 0.4f, 0.95f) : new Color(0.45f, 0.4f, 0.5f, 0.6f);
        img.color = r.colorNormal;
        return r;
    }

    static PiezaRaiz Pieza(Nivel3Puzzle puzzle, RanuraRaiz ranura, float tam, int paso, string texto, bool curva, string expl)
    {
        var c = new Vector2(0.5f, 0.5f);
        var rt = UIFabrica.Rect("Pieza " + (paso > 0 ? "paso " + paso : "distractor"), ranura.transform, c, Vector2.zero, new Vector2(tam - 8, tam - 8), typeof(Image), typeof(CanvasGroup));
        var img = rt.GetComponent<Image>();
        img.sprite = S("UI/pieza");
        img.raycastTarget = true;
        var conducto = UIFabrica.Imagen("Conducto", rt, S(curva ? "UI/conducto_curvo" : "UI/conducto_recto"), Color.white, c, Vector2.zero, new Vector2(tam - 8, tam - 8));
        var placa = UIFabrica.Imagen("Placa", rt, UIFabrica.SpriteDialogo, new Color(1, 1, 1, 0.9f), c, Vector2.zero, new Vector2(124, 118), true);
        var txt = UIFabrica.Texto("Texto", placa.transform, texto, 20, new Color(0.2f, 0.12f, 0.08f), TextAnchor.MiddleCenter, c, Vector2.zero, new Vector2(114, 110), false);
        txt.resizeTextForBestFit = true; txt.resizeTextMinSize = 14; txt.resizeTextMaxSize = 22;
        var p = rt.gameObject.AddComponent<PiezaRaiz>();
        p.paso = paso; p.curva = curva; p.explicacion = expl;
        p.conducto = (RectTransform)conducto.transform; p.imagenConducto = conducto; p.texto = txt; p.puzzle = puzzle;
        p.Ranura = ranura;
        ranura.pieza = p;
        return p;
    }

    // ---------- Interfaz del nivel (HUD, misiones, diálogo y paneles) ----------

    static void ConstruirInterfazNivel(ControladorNivel nivel, TutorialNivel1 tutorial, string titulo)
    {
        var canvas = UIFabrica.Canvas("UI");
        var t = canvas.transform;

        // HUD arriba a la izquierda: rocío y puntaje
        var hud = UIFabrica.Imagen("HUD", t, UIFabrica.SpritePanel, Color.white, new Vector2(0, 1), new Vector2(24, -24), new Vector2(420, 150), true);
        UIFabrica.Imagen("Icono rocio", hud.transform, S("Sprites/Objetos/obj_rocio"), Color.white, new Vector2(0, 1), new Vector2(28, -18), new Vector2(54, 76));
        nivel.textoGotas = UIFabrica.Texto("Gotas", hud.transform, "0", 52, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(100, -16), new Vector2(150, 80));
        nivel.textoPuntaje = UIFabrica.Texto("Puntaje", hud.transform, "Puntaje: 0", 34, UIFabrica.ColorDorado, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(28, -92), new Vector2(380, 50));

        // Arriba a la derecha: tiempo y pausa
        nivel.textoTiempo = UIFabrica.Texto("Tiempo", t, "0:00", 44, UIFabrica.ColorTexto, TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(-150, -40), new Vector2(200, 70));

        // Misión arriba al centro
        var mision = UIFabrica.Imagen("Mision", t, UIFabrica.SpritePanel, Color.white, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(820, 170), true);
        var c = new Vector2(0.5f, 0.5f);
        tutorial.panelMision = (RectTransform)mision.transform;
        tutorial.textoNumero = UIFabrica.Texto("Numero", mision.transform, titulo, 28, UIFabrica.ColorDorado, TextAnchor.MiddleCenter, c, new Vector2(0, 50), new Vector2(780, 40));
        tutorial.textoMision = UIFabrica.Texto("Mision", mision.transform, "", 44, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 0), new Vector2(780, 60));
        tutorial.textoProgreso = UIFabrica.Texto("Progreso", mision.transform, "", 30, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleCenter, c, new Vector2(0, -50), new Vector2(780, 40));

        tutorial.dialogo = DialogoNivel(t);
        PanelesNivel(t, nivel, "A/D caminar · Espacio saltar · E interactuar");
    }

    /// <summary>Cuadro de diálogo del Abuelo Ceiba (arriba, debajo de la misión, para no tapar donde se juega).</summary>
    static DialogoCeiba DialogoNivel(Transform t)
    {
        var c = new Vector2(0.5f, 0.5f);
        var dlg = UIFabrica.Rect("Dialogo Ceiba", t, new Vector2(0.5f, 1), new Vector2(70, -212), new Vector2(1120, 170), typeof(CanvasGroup));
        dlg.GetComponent<CanvasGroup>().blocksRaycasts = false;
        var caja = UIFabrica.Imagen("Caja", dlg, UIFabrica.SpriteDialogo, new Color(1, 1, 1, 0.93f), c, Vector2.zero, new Vector2(1120, 170), true);
        UIFabrica.Estirar((RectTransform)caja.transform);
        var marco = UIFabrica.Imagen("Marco retrato", dlg, UIFabrica.SpriteDialogo, new Color(0.45f, 0.3f, 0.2f), new Vector2(0, 0.5f), new Vector2(-130, -8), new Vector2(190, 230), true);
        var retrato = UIFabrica.Imagen("Retrato", marco.transform, S("Sprites/Ceiba/ceiba_retrato"), Color.white, c, Vector2.zero, new Vector2(166, 208));
        var nombre = UIFabrica.Texto("Nombre", dlg, "Abuelo Ceiba", 30, new Color(0.45f, 0.25f, 0.1f), TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(90, -12), new Vector2(600, 44), false);
        var texto = UIFabrica.Texto("Texto", dlg, "", 30, new Color(0.18f, 0.12f, 0.1f), TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(90, -54), new Vector2(1000, 110), false);
        var d = dlg.gameObject.AddComponent<DialogoCeiba>();
        d.grupo = dlg.GetComponent<CanvasGroup>(); d.texto = texto; d.nombre = nombre; d.retrato = (RectTransform)retrato.transform;
        return d;
    }

    /// <summary>Paneles comunes de cada nivel: botón y panel de pausa, fin del nivel, Game Over y opciones.</summary>
    static void PanelesNivel(Transform t, ControladorNivel nivel, string controles)
    {
        var c = new Vector2(0.5f, 0.5f);
        nivel.botonPausa = UIFabrica.Boton("Pausa", t, "II", new Vector2(1, 1), new Vector2(-28, -28), new Vector2(96, 96), 44);
        UIFabrica.Texto("Ayuda pausa", t, "Esc: pausa", 24, new Color(1, 1, 1, 0.55f), TextAnchor.MiddleRight, new Vector2(1, 1), new Vector2(-28, -134), new Vector2(300, 40));
        var vp = UIFabrica.Ventana("PanelPausa", t, new Vector2(700, 720), out var raizPausa);
        UIFabrica.Texto("Titulo", vp, "Pausa", 72, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 260), new Vector2(600, 100));
        var tb = new Vector2(480, 92);
        nivel.pausaReanudar = UIFabrica.Boton("Reanudar", vp, "Reanudar", c, new Vector2(0, 120), tb);
        nivel.pausaReiniciar = UIFabrica.Boton("Reiniciar", vp, "Reiniciar nivel", c, new Vector2(0, 10), tb);
        nivel.pausaOpciones = UIFabrica.Boton("Opciones", vp, "Opciones", c, new Vector2(0, -100), tb);
        nivel.pausaMenu = UIFabrica.Boton("Menu", vp, "Salir al menú", c, new Vector2(0, -210), tb);
        UIFabrica.Texto("Controles", vp, controles, 24, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleCenter, c, new Vector2(0, -305), new Vector2(660, 40));
        nivel.panelPausa = raizPausa;

        // Fin del nivel
        var vf = UIFabrica.Ventana("PanelFin", t, new Vector2(1100, 800), out var raizFin);
        nivel.finTitulo = UIFabrica.Texto("Titulo", vf, "¡Nivel completado!", 72, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 310), new Vector2(1000, 100));
        UIFabrica.Imagen("Lumi feliz", vf, S("Sprites/Lumi/lumi_feliz_00"), Color.white, c, new Vector2(-380, 120), new Vector2(200, 180));
        nivel.finPuntaje = UIFabrica.Texto("Puntaje", vf, "", 44, UIFabrica.ColorDorado, TextAnchor.MiddleLeft, c, new Vector2(80, 180), new Vector2(700, 60));
        nivel.finTiempo = UIFabrica.Texto("Tiempo", vf, "", 40, UIFabrica.ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(80, 115), new Vector2(700, 60));
        nivel.finMejor = UIFabrica.Texto("Mejor", vf, "", 36, new Color(0.65f, 0.88f, 1f), TextAnchor.MiddleLeft, c, new Vector2(80, 50), new Vector2(700, 60));
        nivel.finMensaje = UIFabrica.Texto("Mensaje", vf, "", 32, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(0, -80), new Vector2(950, 140));
        nivel.finSiguiente = UIFabrica.Boton("Siguiente", vf, "Siguiente nivel", c, new Vector2(0, -215), new Vector2(520, 96), 42);
        nivel.finRepetir = UIFabrica.Boton("Repetir", vf, "Repetir", c, new Vector2(-200, -330), new Vector2(360, 84), 36);
        nivel.finMenu = UIFabrica.Boton("Menu", vf, "Menú", c, new Vector2(200, -330), new Vector2(360, 84), 36);
        nivel.panelFin = raizFin;

        // Game Over (existe en todos los niveles; en el Nivel 1 ninguna regla lo activa)
        var vg = UIFabrica.Ventana("PanelGameOver", t, new Vector2(900, 600), out var raizGO);
        UIFabrica.Texto("Titulo", vg, "La Marchitez ganó esta vez", 56, new Color(0.85f, 0.7f, 1f), TextAnchor.MiddleCenter, c, new Vector2(0, 200), new Vector2(820, 90));
        nivel.gameOverMensaje = UIFabrica.Texto("Mensaje", vg, "", 34, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(0, 60), new Vector2(800, 140));
        nivel.gameOverReintentar = UIFabrica.Boton("Reintentar", vg, "Reintentar", c, new Vector2(0, -90), new Vector2(460, 92));
        nivel.gameOverMenu = UIFabrica.Boton("Menu", vg, "Volver al menú", c, new Vector2(0, -200), new Vector2(460, 92));
        nivel.panelGameOver = raizGO;

        nivel.panelOpciones = UIFabrica.PanelOpciones(t);
    }

    // ======================================================================================
    // Próximamente (niveles que llegan en los siguientes avances)
    // ======================================================================================

    static void ConstruirProximamente()
    {
        NuevaEscena();
        Camara(new Color(0.05f, 0.04f, 0.1f));
        LuzGlobal(0.6f, new Color(0.8f, 0.8f, 1f));
        ObjetoEfectos();
        SistemaEventos();
        var fondo = Fondo("Fondo", S("Fondos/fondo_nivel1"), 11.4f, new Vector3(0, 2.5f, 0), 0, 0, -100);
        foreach (var r in fondo.GetComponentsInChildren<SpriteRenderer>()) r.color = new Color(0.5f, 0.5f, 0.6f);
        Luciernagas(null, new Vector3(0, 2.5f, 0), new Vector3(20, 10, 1), 8);
        var esp = Dibujo("Espora", S("Sprites/Objetos/obj_espora"), null, new Vector3(4.5f, 3.5f, 0), 0.9f, 10);
        esp.gameObject.AddComponent<Flotar>().altura = 0.3f;

        var canvas = UIFabrica.Canvas("UI");
        var c = new Vector2(0.5f, 0.5f);
        UIFabrica.Texto("Titulo", canvas.transform, "Nivel 2 · La Plaga", 76, UIFabrica.ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(-250, 170), new Vector2(1200, 110));
        UIFabrica.Texto("Texto", canvas.transform,
            "Las esporas de la Marchitez se disfrazan de lo que las plantas necesitan.\nEste nivel llega en el siguiente avance del proyecto.",
            36, UIFabrica.ColorTexto, TextAnchor.MiddleCenter, c, new Vector2(-250, 20), new Vector2(1200, 160));
        var volver = UIFabrica.Boton("Volver", canvas.transform, "Volver al menú", c, new Vector2(-250, -160), new Vector2(480, 96));
        new GameObject("Proximamente").AddComponent<Proximamente>().volver = volver;
        Guardar("Proximamente");
    }
}
