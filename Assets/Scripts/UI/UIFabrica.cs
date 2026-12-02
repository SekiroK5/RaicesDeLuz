using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Crea los elementos de interfaz con el mismo estilo en todo el juego (fuente pixelada, botones de musgo y paneles
/// nocturnos). La usa el constructor de escenas del editor para armar los menús, el HUD y los paneles.
/// </summary>
public static class UIFabrica
{
    public static Font Fuente;
    public static Sprite SpriteBoton, SpritePanel, SpriteDialogo, SpriteBlanco;

    public static readonly Color ColorTexto = new Color(0.98f, 0.96f, 0.86f);
    public static readonly Color ColorTitulo = new Color(0.78f, 1f, 0.55f);
    public static readonly Color ColorDorado = new Color(1f, 0.88f, 0.45f);

    public static Canvas Canvas(string nombre, int orden = 0)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = orden;
        var s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        s.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        s.matchWidthOrHeight = 0.5f;
        return c;
    }

    /// <summary>RectTransform con ancla y pivote en el mismo punto (0..1) y posición relativa a ese punto.</summary>
    public static RectTransform Rect(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam, params System.Type[] comps)
    {
        var tipos = new System.Type[comps.Length + 1];
        tipos[0] = typeof(RectTransform);
        comps.CopyTo(tipos, 1);
        var go = new GameObject(nombre, tipos);
        var rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = ancla;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        return rt;
    }

    public static RectTransform Estirar(RectTransform rt, float margen = 0)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.one * margen; rt.offsetMax = -Vector2.one * margen;
        return rt;
    }

    public static Image Imagen(string nombre, Transform padre, Sprite sprite, Color color, Vector2 ancla, Vector2 pos, Vector2 tam, bool rebanada = false)
    {
        var img = Rect(nombre, padre, ancla, pos, tam, typeof(Image)).GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        if (rebanada) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1.5f; }
        else img.preserveAspect = sprite != null && sprite != SpriteBlanco;
        img.raycastTarget = false;
        return img;
    }

    public static Text Texto(string nombre, Transform padre, string contenido, int tam, Color color, TextAnchor alineacion,
                             Vector2 ancla, Vector2 pos, Vector2 tamRect, bool sombra = true)
    {
        var rt = Rect(nombre, padre, ancla, pos, tamRect, typeof(Text));
        var t = rt.GetComponent<Text>();
        t.font = Fuente;
        t.fontSize = tam;
        t.color = color;
        t.alignment = alineacion;
        t.text = contenido;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 0.9f;
        t.raycastTarget = false;
        if (sombra)
        {
            var o = rt.gameObject.AddComponent<Shadow>();
            o.effectColor = new Color(0.05f, 0.03f, 0.1f, 0.85f);
            o.effectDistance = new Vector2(3, -3);
        }
        return t;
    }

    public static Button Boton(string nombre, Transform padre, string etiqueta, Vector2 ancla, Vector2 pos, Vector2 tam, int tamFuente = 40)
    {
        var rt = Rect(nombre, padre, ancla, pos, tam, typeof(Image), typeof(Button), typeof(BotonAnimado));
        var img = rt.GetComponent<Image>();
        img.sprite = SpriteBoton;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1.2f;
        var b = rt.GetComponent<Button>();
        var cb = b.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.15f, 1.25f, 1.1f);
        cb.selectedColor = new Color(1.1f, 1.2f, 1.05f);
        cb.pressedColor = new Color(0.8f, 0.85f, 0.75f);
        cb.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
        cb.colorMultiplier = 1.3f;
        b.colors = cb;
        var t = Texto("Texto", rt, etiqueta, tamFuente, ColorTexto, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, tam);
        Estirar((RectTransform)t.transform, 6);
        return b;
    }

    public static Slider Deslizador(string nombre, Transform padre, Vector2 ancla, Vector2 pos, Vector2 tam)
    {
        var rt = Rect(nombre, padre, ancla, pos, tam, typeof(Slider));
        var fondo = Imagen("Fondo", rt, SpriteBoton, new Color(0.25f, 0.22f, 0.3f), new Vector2(0.5f, 0.5f), Vector2.zero, tam, true);
        Estirar((RectTransform)fondo.transform);
        ((RectTransform)fondo.transform).offsetMin = new Vector2(0, tam.y * 0.3f);
        ((RectTransform)fondo.transform).offsetMax = new Vector2(0, -tam.y * 0.3f);

        var area = Rect("Relleno", rt, new Vector2(0.5f, 0.5f), Vector2.zero, tam);
        Estirar(area);
        area.offsetMin = new Vector2(8, tam.y * 0.3f + 4); area.offsetMax = new Vector2(-8, -tam.y * 0.3f - 4);
        var relleno = Imagen("Barra", area, SpriteBlanco, new Color(0.55f, 0.95f, 0.45f), new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
        var rr = (RectTransform)relleno.transform;
        rr.anchorMin = Vector2.zero; rr.anchorMax = new Vector2(0, 1); rr.offsetMin = rr.offsetMax = Vector2.zero;

        var zona = Rect("ZonaManija", rt, new Vector2(0.5f, 0.5f), Vector2.zero, tam);
        Estirar(zona);
        zona.offsetMin = new Vector2(tam.y * 0.5f, 0); zona.offsetMax = new Vector2(-tam.y * 0.5f, 0);
        var manija = Imagen("Manija", zona, SpriteBoton, new Color(1f, 0.9f, 0.55f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(tam.y, tam.y), true);
        var mr = (RectTransform)manija.transform;
        mr.anchorMin = new Vector2(0, 0); mr.anchorMax = new Vector2(0, 1); mr.sizeDelta = new Vector2(tam.y, 0);
        manija.raycastTarget = true;

        var s = rt.GetComponent<Slider>();
        s.fillRect = rr;
        s.handleRect = mr;
        s.targetGraphic = manija;
        s.minValue = 0; s.maxValue = 1; s.value = 0.7f;
        return s;
    }

    /// <summary>Fondo oscuro que cubre la pantalla y una ventana al centro. Devuelve la ventana.</summary>
    public static RectTransform Ventana(string nombre, Transform padre, Vector2 tam, out GameObject raiz)
    {
        var cubre = Imagen(nombre, padre, SpriteBlanco, new Color(0.02f, 0.02f, 0.06f, 0.7f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Estirar((RectTransform)cubre.transform);
        cubre.raycastTarget = true;
        raiz = cubre.gameObject;
        var v = Imagen("Ventana", cubre.transform, SpritePanel, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, tam, true);
        return (RectTransform)v.transform;
    }

    public static PanelOpciones PanelOpciones(Transform padre)
    {
        var v = Ventana("PanelOpciones", padre, new Vector2(900, 560), out var raiz);
        var c = new Vector2(0.5f, 0.5f);
        Texto("Titulo", v, "Opciones", 64, ColorTitulo, TextAnchor.MiddleCenter, c, new Vector2(0, 205), new Vector2(800, 90));
        Texto("EtiquetaMusica", v, "Música", 40, ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(-230, 80), new Vector2(300, 60));
        var sm = Deslizador("Musica", v, c, new Vector2(110, 80), new Vector2(420, 56));
        var vm = Texto("ValorMusica", v, "70%", 36, ColorDorado, TextAnchor.MiddleRight, c, new Vector2(370, 80), new Vector2(120, 60));
        Texto("EtiquetaEfectos", v, "Efectos", 40, ColorTexto, TextAnchor.MiddleLeft, c, new Vector2(-230, -30), new Vector2(300, 60));
        var se = Deslizador("Efectos", v, c, new Vector2(110, -30), new Vector2(420, 56));
        se.gameObject.AddComponent<DeslizadorConSonido>();
        var ve = Texto("ValorEfectos", v, "80%", 36, ColorDorado, TextAnchor.MiddleRight, c, new Vector2(370, -30), new Vector2(120, 60));
        var cerrar = Boton("Cerrar", v, "Listo", c, new Vector2(0, -180), new Vector2(320, 90));
        var p = raiz.AddComponent<PanelOpciones>();
        p.musica = sm; p.efectos = se; p.valorMusica = vm; p.valorEfectos = ve; p.cerrar = cerrar;
        return p;
    }
}
