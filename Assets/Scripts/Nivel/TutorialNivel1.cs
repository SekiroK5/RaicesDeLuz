using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tutorial interactivo del Nivel 1. Las misiones avanzan solo cuando el jugador HACE la acción (moverse, saltar,
/// recoger, despertar una flor…). El Abuelo Ceiba explica cada paso y una flecha señala el objetivo.
/// </summary>
public class TutorialNivel1 : MonoBehaviour
{
    [Header("Referencias del nivel")]
    public ControlLumi lumi;
    public Transform objetivoMover;
    public Collider2D troncoSalto;
    public Transform primeraGota;
    public FlorDormida florTutorial;
    public Transform meta;
    public int gotasNecesarias = 10;

    [Header("Interfaz")]
    public Text textoNumero;
    public Text textoMision;
    public Text textoProgreso;
    public RectTransform panelMision;
    public DialogoCeiba dialogo;
    public IndicadorObjetivo indicador;

    int paso = -1;
    bool completado, checkpointExplicado, caidaExplicada;
    float siguienteBusqueda;

    struct Mision { public string titulo, dialogo; }

    static readonly Mision[] Misiones =
    {
        new Mision { titulo = "Camina hacia la luz",
            dialogo = "¡Despertaste, pequeña semilla! Soy el Abuelo Ceiba. Usa A y D (o las flechas) para caminar hacia la luz." },
        new Mision { titulo = "Salta al tronco",
            dialogo = "¡Muy bien! Ahora salta al tronco con ESPACIO. Si mantienes la tecla, saltas más alto." },
        new Mision { titulo = "Recoge tu primera gota de rocío",
            dialogo = "¿Ves esa gota que brilla? Es rocío. Recógela: las plantas necesitamos agua para vivir." },
        new Mision { titulo = "Despierta la flor dormida (tecla E)",
            dialogo = "La Marchitez dejó dormida a esa flor. Acércate y presiona E para despertarla." },
        new Mision { titulo = "Junta 10 gotas de rocío",
            dialogo = "¡Mira cómo brilla! Las flores despiertas te impulsan muy alto: úsalas y junta 10 gotas de rocío. Dicen que allá arriba se esconden semillas doradas…" },
        new Mision { titulo = "Lleva el rocío a mis raíces",
            dialogo = "¡Ya tienes suficiente rocío! Llévalo a mis raíces, al final del sendero." },
    };

    void Start()
    {
        var nivel = ControladorNivel.Actual;
        if (nivel != null)
        {
            nivel.AlActivarCheckpoint += () =>
            {
                if (checkpointExplicado) return;
                checkpointExplicado = true;
                Decir("Ese brote guarda tu camino. Si te caes, volverás aquí sin perder nada.", 4.5f);
            };
            nivel.AlCaer += () =>
            {
                if (caidaExplicada) return;
                caidaExplicada = true;
                Decir("¡No pasa nada! Aquí nadie pierde puntos por equivocarse. Inténtalo otra vez.", 4f);
            };
        }
        StartCoroutine(Comenzar());
    }

    IEnumerator Comenzar()
    {
        yield return new WaitForSeconds(0.8f);
        Avanzar();
    }

    void Update()
    {
        if (paso < 0 || completado) return;
        var nivel = ControladorNivel.Actual;
        bool listo = false;
        switch (paso)
        {
            case 0: listo = lumi.transform.position.x >= objetivoMover.position.x; break;
            case 1: listo = lumi.EnSuelo && lumi.SueloActual == troncoSalto; break;
            case 2: listo = nivel.Gotas >= 1; break;
            case 3: listo = florTutorial.Despierta; break;
            case 4:
                textoProgreso.text = $"Rocío: {nivel.Gotas} / {gotasNecesarias}";
                if (Time.time > siguienteBusqueda) { siguienteBusqueda = Time.time + 0.4f; indicador.Apuntar(GotaMasCercana()); }
                listo = nivel.Gotas >= gotasNecesarias;
                break;
            case 5: textoProgreso.text = $"Rocío: {nivel.Gotas} / {gotasNecesarias}  (¡listo!)"; break;
        }
        if (listo) Avanzar();
        // Pequeño latido del panel de misión al cambiar
        panelMision.localScale = Vector3.Lerp(panelMision.localScale, Vector3.one, Time.deltaTime * 6);
    }

    void Avanzar()
    {
        if (paso >= 0)
        {
            AudioJuego.Reproducir(Sfx.Brote, 1.2f);
            Efectos.Estallido(lumi.transform.position + Vector3.up * 1.2f, new Color(0.6f, 1f, 0.5f), new Color(1f, 1f, 0.6f), 12, 2.5f, 0.2f);
        }
        paso++;
        if (paso >= Misiones.Length) return;
        var m = Misiones[paso];
        textoNumero.text = $"Misión {paso + 1} de {Misiones.Length}";
        textoMision.text = m.titulo;
        textoProgreso.text = "";
        panelMision.localScale = Vector3.one * 1.12f;
        // Todos los mensajes se ocultan solos: la instrucción sigue visible en el panel de misión
        Decir(m.dialogo, 7f);
        switch (paso)
        {
            case 0: indicador.Apuntar(objetivoMover); break;
            case 1: indicador.Apuntar(troncoSalto.transform); break;
            case 2: indicador.Apuntar(primeraGota); break;
            case 3: indicador.Apuntar(florTutorial.transform); break;
            case 4: indicador.Apuntar(GotaMasCercana()); break;
            case 5: indicador.Apuntar(meta); break;
        }
    }

    Transform GotaMasCercana()
    {
        Transform mejor = null;
        float mejorD = float.MaxValue;
        foreach (var g in FindObjectsByType<Rocio>(FindObjectsSortMode.None))
        {
            float d = Mathf.Abs(g.transform.position.x - lumi.transform.position.x) + Mathf.Abs(g.transform.position.y - lumi.transform.position.y) * 0.5f;
            if (d < mejorD) { mejorD = d; mejor = g.transform; }
        }
        return mejor;
    }

    public void Decir(string texto, float duracion) => dialogo.Decir(texto, duracion);

    /// <summary>La llama la meta al terminar: cierra la última misión.</summary>
    public void Completar()
    {
        completado = true;
        indicador.Apuntar(null);
        textoNumero.text = "¡Misiones completas!";
        textoMision.text = "El Abuelo Ceiba despertó";
        textoProgreso.text = "";
        panelMision.localScale = Vector3.one * 1.12f;
    }
}
