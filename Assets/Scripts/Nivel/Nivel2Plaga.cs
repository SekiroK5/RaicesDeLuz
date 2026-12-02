using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nivel 2 "La Plaga" (zona de fuego). Las esporas de la Marchitez se disfrazan de conceptos de la fotosíntesis.
/// En cada oleada hay una consigna (por ejemplo, "lo que la planta ABSORBE") y Lumi debe lanzar semillas de luz SOLO
/// a los objetivos correctos.
/// - Munición limitada, visible en el HUD.
/// - Error: resta puntos y activa la RECARGA: 2.5 s sin poder lanzar mientras el Abuelo Ceiba explica la respuesta.
/// - Victoria: 5 aciertos en cada una de las 3 oleadas (15 en total).
/// - Derrota: perder las 3 hojas de vida (cada objetivo correcto que escapa quita una) o quedarse sin semillas.
/// - Es más difícil que el Nivel 1: hay presión, y cada oleada trae más objetivos y más rápidos.
/// </summary>
public class Nivel2Plaga : MonoBehaviour
{
    [System.Serializable]
    public class Concepto
    {
        public string nombre;
        public bool correcto;
        public string explicacion;
        public Concepto(string n, bool c, string e) { nombre = n; correcto = c; explicacion = e; }
    }

    public class Oleada
    {
        public string consigna, inicio;
        public Concepto[] conceptos;
        public float intervalo, velocidad;
        public int maxEnPantalla;
    }

    [Header("Referencias")]
    public ControladorNivel nivel;
    public LanzadorSemillas lanzador;
    public DialogoCeiba dialogo;
    public Objetivo prefabEspora, prefabOruga, prefabHongo;
    public Transform[] patrullas;            // Plataformas donde caminan las orugas (centro y medio ancho en escala X)
    public float alturaAparicion = 10.5f, limiteIzq = -9f, limiteDer = 9f, ySuelo = 0f;

    [Header("Interfaz")]
    public Text textoConsigna, textoOleada, textoAciertos, textoMunicion;
    public Image[] hojas;
    public GameObject panelRecarga;
    public Image barraRecarga;
    public Text textoPista;

    [Header("Reglas")]
    public int municionInicial = 32;
    public int vidas = 3;
    public int aciertosPorOleada = 5;
    public float duracionRecarga = 2.5f;
    public int puntosAcierto = 50, puntosError = -20;

    readonly List<Objetivo> activos = new List<Objetivo>();
    Oleada[] oleadas;
    int oleada = -1, aciertosOleada, aciertosTotales, errores;
    bool entreOleadas = true, recargando;
    float siguienteAparicion;

    // Durante la recarga (minipausa educativa) los enemigos se detienen y no aparecen nuevos
    public bool Jugando => nivel != null && nivel.Jugando && !entreOleadas && !recargando;

    void Awake()
    {
        oleadas = new[]
        {
            new Oleada {
                consigna = "Lanza semillas solo a lo que la planta ABSORBE",
                inicio = "¡Cuidado, Lumi! Las esporas se disfrazan de lo que una planta necesita. Lanza tus semillas de luz SOLO a lo que la planta ABSORBE para hacer la fotosíntesis. Apunta con el mouse y haz clic.",
                intervalo = 1.9f, velocidad = 1.1f, maxEnPantalla = 4,
                conceptos = new[] {
                    new Concepto("Agua", true, "¡Sí! La raíz absorbe el agua del suelo."),
                    new Concepto("Luz solar", true, "¡Sí! La hoja capta la luz del sol con la clorofila."),
                    new Concepto("CO2", true, "¡Sí! El dióxido de carbono entra por los estomas de la hoja."),
                    new Concepto("Minerales", true, "¡Sí! La raíz absorbe minerales junto con el agua."),
                    new Concepto("Oxígeno", false, "El oxígeno NO se absorbe en la fotosíntesis: es lo que la planta LIBERA al final."),
                    new Concepto("Glucosa", false, "La glucosa es el azúcar que la planta PRODUCE; no la toma de afuera."),
                    new Concepto("Humo", false, "El humo contamina el aire. La planta necesita CO2 limpio, no humo."),
                    new Concepto("Plástico", false, "El plástico es basura: ninguna planta lo absorbe ni lo usa."),
                }
            },
            new Oleada {
                consigna = "Ahora lanza solo a lo que la planta PRODUCE",
                inicio = "¡Muy bien! Ahora cambia la regla: lanza SOLO a lo que la planta PRODUCE con la fotosíntesis.",
                intervalo = 1.6f, velocidad = 1.4f, maxEnPantalla = 5,
                conceptos = new[] {
                    new Concepto("Oxígeno", true, "¡Correcto! La planta libera oxígeno al aire."),
                    new Concepto("Glucosa", true, "¡Correcto! La glucosa es el alimento que fabrica la planta."),
                    new Concepto("Azúcar", true, "¡Correcto! La glucosa es un azúcar: el alimento de la planta."),
                    new Concepto("Agua", false, "El agua no se produce: la raíz la ABSORBE del suelo."),
                    new Concepto("CO2", false, "El CO2 entra por los estomas: la planta lo absorbe, no lo produce."),
                    new Concepto("Luz solar", false, "La luz viene del sol. La planta la capta, no la produce."),
                    new Concepto("Minerales", false, "Los minerales vienen del suelo y entran por la raíz."),
                }
            },
            new Oleada {
                consigna = "Lanza solo a lo que está en la HOJA",
                inicio = "¡Última oleada! La fotosíntesis ocurre en la hoja. Lanza SOLO a las partes que están EN LA HOJA.",
                intervalo = 1.3f, velocidad = 1.75f, maxEnPantalla = 6,
                conceptos = new[] {
                    new Concepto("Clorofila", true, "¡Exacto! La clorofila es el pigmento verde de la hoja que capta la luz."),
                    new Concepto("Estomas", true, "¡Exacto! Los estomas son poros de la hoja por donde entra el CO2."),
                    new Concepto("Cloroplastos", true, "¡Exacto! En los cloroplastos de la hoja ocurre la fotosíntesis."),
                    new Concepto("Nervaduras", true, "¡Exacto! Las nervaduras llevan el agua por la hoja."),
                    new Concepto("Raíz", false, "La raíz está bajo tierra y absorbe agua; no es parte de la hoja."),
                    new Concepto("Pelos radicales", false, "Los pelos radicales están en la raíz y ayudan a absorber agua."),
                    new Concepto("Polen", false, "El polen está en la flor y sirve para la reproducción."),
                    new Concepto("Semilla", false, "La semilla está en el fruto: de ella nace una planta nueva."),
                }
            },
        };
    }

    void Start()
    {
        lanzador.Municion = municionInicial;
        ActualizarHUD();
        panelRecarga.SetActive(false);
        StartCoroutine(SiguienteOleada());
    }

    IEnumerator SiguienteOleada()
    {
        entreOleadas = true;
        foreach (var o in activos) if (o != null) Destroy(o.gameObject);
        activos.Clear();
        oleada++;
        aciertosOleada = 0;
        var ol = oleadas[oleada];
        textoOleada.text = $"Oleada {oleada + 1} de {oleadas.Length}";
        textoConsigna.text = ol.consigna;
        ActualizarHUD();
        dialogo.Decir(ol.inicio, 6f);
        AudioJuego.Reproducir(Sfx.Brote);
        yield return new WaitForSeconds(oleada == 0 ? 4.5f : 3f);
        entreOleadas = false;
        siguienteAparicion = Time.time + 0.5f;
    }

    void Update()
    {
        if (!Jugando) return;
        activos.RemoveAll(o => o == null);
        var ol = oleadas[oleada];
        if (Time.time >= siguienteAparicion && activos.Count < ol.maxEnPantalla)
        {
            siguienteAparicion = Time.time + ol.intervalo * Random.Range(0.8f, 1.2f);
            Aparecer(ol);
        }
        // Sin semillas y sin semillas en el aire: ya no se puede ganar
        if (lanzador.Municion <= 0 && Proyectil.EnVuelo <= 0 && aciertosTotales < aciertosPorOleada * oleadas.Length)
            nivel.PerderNivel("Te quedaste sin semillas de luz. Recuerda: cada semilla cuenta, lanza solo a lo correcto.");
    }

    void Aparecer(Oleada ol)
    {
        // Un poco más de la mitad de los objetivos son correctos, para que siempre haya a qué lanzar
        bool correcto = Random.value < 0.55f;
        var lista = System.Array.FindAll(ol.conceptos, c => c.correcto == correcto);
        var concepto = lista[Random.Range(0, lista.Length)];

        float r = Random.value;
        Objetivo prefab;
        Vector3 pos;
        float izq = limiteIzq, der = limiteDer;
        if (r < 0.5f || patrullas.Length == 0)
        {
            prefab = prefabEspora;
            pos = new Vector3(Random.Range(limiteIzq + 1.5f, limiteDer - 1.5f), alturaAparicion, 0);
        }
        else if (r < 0.8f)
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
        obj.Iniciar(this, concepto.nombre, concepto.correcto, ol.velocidad * (prefab == prefabEspora ? 1f : 1.6f), izq, der, ySuelo);
        activos.Add(obj);
        Efectos.Estallido(pos + Vector3.up * 0.5f, new Color(0.55f, 0.5f, 0.65f), new Color(0.75f, 0.6f, 0.9f), 10, 1.5f, 0.2f);
    }

    Concepto Buscar(string nombre)
    {
        foreach (var c in oleadas[oleada].conceptos) if (c.nombre == nombre) return c;
        return null;
    }

    public void Impacto(Objetivo o)
    {
        var c = Buscar(o.Concepto);
        if (o.Correcto)
        {
            aciertosOleada++;
            aciertosTotales++;
            nivel.SumarPuntos(puntosAcierto, o.transform.position);
            AudioJuego.Reproducir(Sfx.Acierto, 1f + aciertosOleada * 0.04f);
            Efectos.Estallido(o.transform.position, new Color(1f, 0.9f, 0.4f), new Color(0.6f, 1f, 0.5f), 30, 4f, 0.28f);
            if (c != null) dialogo.Decir(c.explicacion, 2f);
            ActualizarHUD();
            if (aciertosOleada >= aciertosPorOleada)
            {
                if (oleada + 1 < oleadas.Length) StartCoroutine(SiguienteOleada());
                else StartCoroutine(Ganar());
            }
        }
        else
        {
            errores++;
            nivel.SumarPuntos(puntosError, o.transform.position);
            AudioJuego.Reproducir(Sfx.Error);
            Efectos.Estallido(o.transform.position, new Color(0.5f, 0.4f, 0.55f), new Color(0.8f, 0.3f, 0.4f), 20, 3f, 0.25f);
            StartCoroutine(Recarga(c != null ? c.explicacion : "Ese no era. Lee bien la consigna."));
        }
    }

    public void Escapo(Objetivo o)
    {
        // Solo cuentan las esporas correctas que llegan al suelo; orugas y hongos que se van no quitan vidas
        if (!o.Correcto || !Jugando || o.comportamiento != Comportamiento.CaerZigzag) return;
        vidas--;
        AudioJuego.Reproducir(Sfx.Caida);
        dialogo.Decir($"¡La espora «{o.Concepto}» tocó el suelo! Era una respuesta correcta. Te quedan {Mathf.Max(0, vidas)} hojas.", 3f);
        ActualizarHUD();
        if (vidas <= 0) nivel.PerderNivel("La Marchitez se llevó tus tres hojas. Las esporas con la respuesta correcta que tocan el suelo también cuentan: ¡atrápalas a tiempo!");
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

    IEnumerator Ganar()
    {
        entreOleadas = true;
        foreach (var o in activos) if (o != null) Efectos.Estallido(o.transform.position, new Color(1f, 0.9f, 0.4f), Color.white, 20, 3f, 0.25f);
        foreach (var o in activos) if (o != null) Destroy(o.gameObject);
        activos.Clear();
        nivel.lumi.Celebrar();
        dialogo.Decir("¡Lo lograste! Ya distingues lo que la planta absorbe, lo que produce y dónde ocurre todo. La Marchitez se esconde dentro de mi tronco…", 0);
        yield return new WaitForSeconds(3.5f);
        int bono = lanzador.Municion * 10 + vidas * 100;
        nivel.TerminarNivel(bono, $"Aciertos: {aciertosTotales} · Errores: {errores}. Bono por semillas que te sobraron y hojas de vida. En el último nivel ordenarás los pasos de la fotosíntesis.");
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
