using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum Faccion { Entra, Produce, Contamina }

/// <summary>
/// Nivel 2 "La Plaga" (zona de fuego). Cada oleada cuenta una parte del proceso de la fotosíntesis:
///   Oleada 1 → lo que ENTRA a la planta (AZUL), Oleada 2 → lo que PRODUCE (DORADO), Oleada 3 → lo que la CONTAMINA (ROJO).
/// Cada figura significa siempre lo mismo: por ejemplo, la espora azul es el CO2 y el gusanito dorado es la glucosa.
/// En cada oleada solo se dispara al color de esa oleada; los demás se dejan pasar.
/// - Antes de empezar: pantalla "Cómo se juega" con demostración animada y la tabla de figuras por color.
/// - Antes de cada oleada: pantalla corta con las figuras que hay que atacar.
/// - Durante la oleada no hay diálogos: solo la RECARGA (minipausa educativa) si se falla.
/// - Al terminar cada oleada: el Abuelo Ceiba explica esa parte del proceso.
/// - Munición limitada; derrota si se acaban las semillas o las 5 hojas (las esporas correctas que tocan el suelo).
/// </summary>
public class Nivel2Plaga : MonoBehaviour
{
    public class Figura
    {
        public Faccion faccion;
        public Comportamiento tipo;
        public string concepto;
        public Figura(Faccion f, Comportamiento t, string c) { faccion = f; tipo = t; concepto = c; }
    }

    public class Oleada
    {
        public Faccion objetivo;
        public Faccion[] evitar;
        public string tema, explicacion;
        public float intervalo, velocidad;
        public int maxEnPantalla;
    }

    [Header("Referencias")]
    public ControladorNivel nivel;
    public LanzadorSemillas lanzador;
    public Objetivo prefabEspora, prefabOruga, prefabHongo;
    public Sprite spriteEspora, spriteOruga, spriteHongo;
    public Transform[] patrullas;
    public float alturaAparicion = 8.4f, limiteIzq = -9f, limiteDer = 9f, ySuelo = 0f;

    [Header("Interfaz")]
    public Text textoConsigna, textoOleada, textoAciertos, textoMunicion;
    public Image[] hojas;
    public GameObject panelRecarga;
    public Image barraRecarga;
    public Text textoPista;
    public PantallaModal pantallaComoJugar, pantallaOleada, pantallaExplicacion;
    public DemoAnimada demo;
    public GameObject avisoOleada;
    public Text textoAvisoOleada;

    [Header("Reglas")]
    public int municionInicial = 32;
    public int vidas = 5;
    public int aciertosPorOleada = 5;
    public float duracionRecarga = 2.5f;
    public int puntosAcierto = 50, puntosError = -20;

    /// <summary>Las 9 figuras: cada color tiene una espora, un gusanito y un honguito, y cada uno es un concepto.</summary>
    public static readonly Figura[] Figuras =
    {
        new Figura(Faccion.Entra, Comportamiento.CaerZigzag, "CO2"),
        new Figura(Faccion.Entra, Comportamiento.Patrullar, "Agua"),
        new Figura(Faccion.Entra, Comportamiento.Saltar, "Minerales"),
        new Figura(Faccion.Produce, Comportamiento.CaerZigzag, "Oxígeno"),
        new Figura(Faccion.Produce, Comportamiento.Patrullar, "Glucosa"),
        new Figura(Faccion.Produce, Comportamiento.Saltar, "Almidón"),
        new Figura(Faccion.Contamina, Comportamiento.CaerZigzag, "Humo"),
        new Figura(Faccion.Contamina, Comportamiento.Patrullar, "Plástico"),
        new Figura(Faccion.Contamina, Comportamiento.Saltar, "Basura"),
    };

    public static Color ColorDe(Faccion f)
    {
        switch (f)
        {
            case Faccion.Entra: return new Color(0.35f, 0.7f, 1f);
            case Faccion.Produce: return new Color(1f, 0.8f, 0.2f);
            default: return new Color(1f, 0.35f, 0.3f);
        }
    }

    public static string ColorNombre(Faccion f) => f == Faccion.Entra ? "AZULES" : f == Faccion.Produce ? "DORADOS" : "ROJOS";
    public static string Significado(Faccion f) => f == Faccion.Entra ? "lo que entra a la planta" : f == Faccion.Produce ? "lo que la planta produce" : "lo que la contamina";
    static string Hex(Faccion f) => ColorUtility.ToHtmlStringRGB(ColorDe(f));

    readonly List<Objetivo> activos = new List<Objetivo>();
    Oleada[] oleadas;
    int oleada = -1, aciertosOleada, aciertosTotales, errores;
    bool entreOleadas = true, recargando;
    float siguienteAparicion;

    // Entre oleadas y durante la recarga (minipausa educativa) los enemigos se detienen y no aparecen nuevos
    public bool Jugando => nivel != null && nivel.Jugando && !entreOleadas && !recargando;

    void Awake()
    {
        oleadas = new[]
        {
            new Oleada { objetivo = Faccion.Entra, evitar = new[] { Faccion.Produce }, tema = "Lo que ENTRA a la planta",
                intervalo = 1.9f, velocidad = 0.9f, maxEnPantalla = 4,
                explicacion = "¡Felicidades! Acabas de conocer lo que ENTRA a la planta para hacer la fotosíntesis:\n\n" +
                              "• El AGUA y los MINERALES entran por la raíz y suben por el tallo.\n" +
                              "• El CO2 entra por los estomas, unos poros diminutos de la hoja.\n" +
                              "• Y la LUZ del sol la atrapa la clorofila, lo verde de la hoja.\n\n" +
                              "Con esos ingredientes, la planta puede fabricar su propio alimento." },
            new Oleada { objetivo = Faccion.Produce, evitar = new[] { Faccion.Entra, Faccion.Contamina }, tema = "Lo que la planta PRODUCE",
                intervalo = 1.6f, velocidad = 1.3f, maxEnPantalla = 5,
                explicacion = "¡Muy bien! Esto es lo que la planta PRODUCE con esos ingredientes:\n\n" +
                              "• GLUCOSA: un azúcar que es su alimento y le da energía para crecer.\n" +
                              "• ALMIDÓN: así guarda la glucosa que le sobra, en raíces, tallos y semillas.\n" +
                              "• OXÍGENO: lo libera al aire… ¡es el que nosotros respiramos!" },
            new Oleada { objetivo = Faccion.Contamina, evitar = new[] { Faccion.Entra, Faccion.Produce }, tema = "Lo que CONTAMINA a la planta",
                intervalo = 1.3f, velocidad = 1.7f, maxEnPantalla = 6,
                explicacion = "¡Limpiaste el bosque! La CONTAMINACIÓN daña todo el proceso:\n\n" +
                              "• El HUMO ensucia el aire y tapa los estomas: entra menos CO2.\n" +
                              "• El PLÁSTICO y la BASURA ensucian el suelo y el agua que absorbe la raíz.\n\n" +
                              "Así se completa el ciclo: lo que ENTRA → lo que se PRODUCE → y lo que hay que cuidar para que nada lo CONTAMINE." },
        };
    }

    void Start()
    {
        lanzador.Municion = municionInicial;
        panelRecarga.SetActive(false);
        avisoOleada.SetActive(false);
        ActualizarHUD();
        StartCoroutine(Partida());
    }

    Sprite SpriteDe(Comportamiento t) => t == Comportamiento.CaerZigzag ? spriteEspora : t == Comportamiento.Patrullar ? spriteOruga : spriteHongo;

    IEnumerator Partida()
    {
        demo.Configurar(ColorDe(Faccion.Entra), "CO2", ColorDe(Faccion.Produce), "Oxígeno");
        yield return pantallaComoJugar.Mostrar("Cómo se juega", "", "¡Entendido!");
        for (oleada = 0; oleada < oleadas.Length; oleada++)
        {
            yield return JugarOleada(oleadas[oleada]);
            if (!nivel.Jugando) yield break;   // Game Over
            string boton = oleada + 1 < oleadas.Length ? $"¡Sí! Vamos a la oleada {oleada + 2}" : "Continuar";
            yield return pantallaExplicacion.Mostrar("El Abuelo Ceiba te explica", oleadas[oleada].explicacion, boton);
        }
        int bono = lanzador.Municion * 10 + vidas * 100;
        nivel.TerminarNivel(bono, $"Aciertos: {aciertosTotales} · Errores: {errores}. Bono por {lanzador.Municion} semillas sobrantes y {vidas} hojas. En el último nivel ordenarás los pasos de la fotosíntesis dentro del tronco.");
    }

    IEnumerator JugarOleada(Oleada ol)
    {
        entreOleadas = true;
        aciertosOleada = 0;
        textoOleada.text = $"Oleada {oleada + 1} de {oleadas.Length}";
        textoConsigna.text = $"Dispara a los <color=#{Hex(ol.objetivo)}>{ColorNombre(ol.objetivo)}</color> · {Significado(ol.objetivo)}";
        ActualizarHUD();

        // Pantalla corta: solo las figuras del color que hay que atacar
        var figuras = System.Array.FindAll(Figuras, f => f.faccion == ol.objetivo);
        pantallaOleada.Figuras(System.Array.ConvertAll(figuras, f => SpriteDe(f.tipo)), ColorDe(ol.objetivo), System.Array.ConvertAll(figuras, f => f.concepto));
        yield return pantallaOleada.Mostrar($"Oleada {oleada + 1} · {ol.tema}",
            $"Dispara solo a los <color=#{Hex(ol.objetivo)}>{ColorNombre(ol.objetivo)}</color>. A los demás, déjalos pasar.", "¡Vamos!");

        AudioJuego.Reproducir(Sfx.Brote);
        entreOleadas = false;
        siguienteAparicion = Time.time + 0.4f;
        while (aciertosOleada < aciertosPorOleada && nivel.Jugando) yield return null;
        if (!nivel.Jugando) yield break;

        // Oleada superada
        entreOleadas = true;
        foreach (var o in activos) if (o != null) { Efectos.Estallido(o.transform.position, Color.white, new Color(1f, 0.9f, 0.5f), 12, 2f, 0.2f); Destroy(o.gameObject); }
        activos.Clear();
        textoAvisoOleada.text = $"¡Oleada {oleada + 1} superada!";
        avisoOleada.SetActive(true);
        AudioJuego.Reproducir(Sfx.Victoria);
        if (oleada + 1 == oleadas.Length) nivel.lumi.Celebrar();
        yield return new WaitForSeconds(1.8f);
        avisoOleada.SetActive(false);
    }

    void Update()
    {
        if (!Jugando) return;
        // Modo de prueba (solo con ?prueba=1): la tecla N cuenta como un acierto, para revisar rápido el flujo de oleadas
        if (Escenas.ModoPrueba && UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.nKey.wasPressedThisFrame)
        {
            aciertosOleada++; aciertosTotales++; nivel.SumarPuntos(puntosAcierto, nivel.lumi.transform.position + Vector3.up * 2); ActualizarHUD();
        }
        activos.RemoveAll(o => o == null);
        var ol = oleadas[oleada];
        if (Time.time >= siguienteAparicion && activos.Count < ol.maxEnPantalla)
        {
            siguienteAparicion = Time.time + ol.intervalo * Random.Range(0.8f, 1.2f);
            Aparecer(ol);
        }
        // Sin semillas y sin semillas en el aire: ya no se puede ganar
        if (lanzador.Municion <= 0 && Proyectil.EnVuelo <= 0)
            nivel.PerderNivel("Te quedaste sin semillas de luz. Cada semilla cuenta: lanza solo al color de la oleada.");
    }

    void Aparecer(Oleada ol)
    {
        // Un poco más de la mitad de los objetivos son del color correcto, para que siempre haya a qué lanzar
        bool correcto = Random.value < 0.55f;
        Faccion fac = correcto ? ol.objetivo : ol.evitar[Random.Range(0, ol.evitar.Length)];
        var opciones = System.Array.FindAll(Figuras, f => f.faccion == fac);
        var fig = opciones[Random.Range(0, opciones.Length)];

        Objetivo prefab;
        Vector3 pos;
        float izq = limiteIzq, der = limiteDer;
        if (fig.tipo == Comportamiento.CaerZigzag)
        {
            prefab = prefabEspora;
            pos = new Vector3(Random.Range(limiteIzq + 1.5f, limiteDer - 1.5f), alturaAparicion, 0);
        }
        else if (fig.tipo == Comportamiento.Patrullar)
        {
            prefab = prefabOruga;
            var p = patrullas[Random.Range(0, patrullas.Length)];
            float medio = p.localScale.x / 2;
            izq = p.position.x - medio; der = p.position.x + medio;
            pos = new Vector3(Random.value < 0.5f ? izq : der, p.position.y, 0);
        }
        else
        {
            prefab = prefabHongo;
            pos = new Vector3(Random.value < 0.5f ? limiteIzq + 0.5f : limiteDer - 0.5f, ySuelo, 0);
        }
        var obj = Instantiate(prefab, pos, Quaternion.identity);
        obj.gameObject.SetActive(true);
        obj.Iniciar(this, fig.concepto, correcto, ColorDe(fac), ol.velocidad * (prefab == prefabEspora ? 1f : 1.6f), izq, der, ySuelo);
        activos.Add(obj);
        var c = ColorDe(fac);
        Efectos.Estallido(pos + Vector3.up * 0.5f, c, Color.Lerp(c, Color.white, 0.5f), 10, 1.5f, 0.2f);
    }

    public void Impacto(Objetivo o)
    {
        if (o.Correcto)
        {
            aciertosOleada++;
            aciertosTotales++;
            nivel.SumarPuntos(puntosAcierto, o.transform.position);
            AudioJuego.Reproducir(Sfx.Acierto, 1f + aciertosOleada * 0.04f);
            Efectos.Estallido(o.transform.position, new Color(1f, 0.9f, 0.4f), new Color(0.6f, 1f, 0.5f), 30, 4f, 0.28f);
            ActualizarHUD();
        }
        else
        {
            errores++;
            nivel.SumarPuntos(puntosError, o.transform.position);
            AudioJuego.Reproducir(Sfx.Error);
            Efectos.Estallido(o.transform.position, new Color(0.5f, 0.4f, 0.55f), new Color(0.8f, 0.3f, 0.4f), 20, 3f, 0.25f);
            var fig = System.Array.Find(Figuras, f => f.concepto == o.Concepto);
            var ol = oleadas[oleada];
            string pista = $"«{o.Concepto}» es <color=#{Hex(fig.faccion)}>{ColorNombre(fig.faccion).TrimEnd('S').TrimEnd('E')}</color>: {Significado(fig.faccion)}. " +
                           $"En esta oleada dispara solo a los <color=#{Hex(ol.objetivo)}>{ColorNombre(ol.objetivo)}</color>.";
            StartCoroutine(Recarga(pista));
        }
    }

    public void Escapo(Objetivo o)
    {
        // Solo cuentan las esporas del color correcto que llegan al suelo; gusanitos y honguitos que se van no quitan vidas
        if (!o.Correcto || !Jugando || o.comportamiento != Comportamiento.CaerZigzag) return;
        vidas--;
        AudioJuego.Reproducir(Sfx.Caida);
        Efectos.TextoFlotante(o.transform.position + Vector3.up, "-1 hoja", new Color(1f, 0.5f, 0.5f));
        ActualizarHUD();
        if (vidas <= 0) nivel.PerderNivel("La Marchitez se llevó tus hojas. Las esporas del color de la oleada que tocan el suelo también cuentan: ¡atrápalas a tiempo!");
    }

    /// <summary>Minipausa educativa: el lanzador se recarga mientras se muestra la pista correcta.</summary>
    IEnumerator Recarga(string pista)
    {
        lanzador.Recargando = true;
        recargando = true;
        panelRecarga.SetActive(true);
        textoPista.text = pista;
        for (float t = 0; t < duracionRecarga; t += Time.deltaTime)
        {
            barraRecarga.fillAmount = t / duracionRecarga;
            yield return null;
        }
        panelRecarga.SetActive(false);
        lanzador.Recargando = false;
        recargando = false;
    }

    void ActualizarHUD()
    {
        textoAciertos.text = $"Aciertos: {aciertosOleada} / {aciertosPorOleada}";
        textoMunicion.text = "x " + lanzador.Municion;
        for (int i = 0; i < hojas.Length; i++) hojas[i].color = i < vidas ? Color.white : new Color(0.2f, 0.2f, 0.25f, 0.6f);
    }

    void LateUpdate()
    {
        if (textoMunicion != null) textoMunicion.text = "x " + lanzador.Municion;
    }
}
