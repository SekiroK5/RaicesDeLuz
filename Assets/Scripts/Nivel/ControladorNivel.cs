using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum EstadoNivel { Jugando, Pausado, FinNivel, GameOver }

/// <summary>
/// Estados de cada nivel (Jugar, Pausado, Fin del Nivel y Game Over), puntaje, tiempo y HUD. Es el mismo componente
/// en los tres niveles; cada nivel solo cambia sus reglas.
/// </summary>
public class ControladorNivel : MonoBehaviour
{
    public static ControladorNivel Actual { get; private set; }

    [Header("Nivel")]
    public int numeroNivel = 1;
    public string nombreNivel = "El Despertar";
    public ControlLumi lumi;
    public Tema musica = Tema.Bosque;

    [Header("HUD")]
    public Text textoPuntaje;
    public Text textoTiempo;
    public Text textoGotas;
    public Button botonPausa;

    [Header("Paneles")]
    public GameObject panelPausa;
    public GameObject panelFin;
    public GameObject panelGameOver;
    public PanelOpciones panelOpciones;

    [Header("Pausa")]
    public Button pausaReanudar, pausaReiniciar, pausaOpciones, pausaMenu;

    [Header("Fin del nivel")]
    public Text finTitulo, finPuntaje, finTiempo, finMejor, finMensaje;
    public Button finSiguiente, finRepetir, finMenu;

    [Header("Game Over")]
    public Text gameOverMensaje;
    public Button gameOverReintentar, gameOverMenu;

    public EstadoNivel Estado { get; private set; } = EstadoNivel.Jugando;
    public int Puntaje { get; private set; }
    public float Tiempo { get; private set; }
    public int Gotas { get; set; }
    public int Flores { get; set; }
    public int Caidas { get; set; }
    public int Secretos { get; set; }
    public Vector3 PuntoReaparicion { get; set; }

    public System.Action AlCaer;
    public System.Action AlActivarCheckpoint;
    public System.Action AlTerminar;

    public bool Jugando => Estado == EstadoNivel.Jugando;

    void Awake()
    {
        Actual = this;
        Time.timeScale = 1;
        Guardado.IniciarPartida();
        if (lumi != null) PuntoReaparicion = lumi.transform.position;

        botonPausa.onClick.AddListener(Pausar);
        pausaReanudar.onClick.AddListener(Reanudar);
        pausaReiniciar.onClick.AddListener(Reiniciar);
        pausaOpciones.onClick.AddListener(() => { Clic(); panelOpciones.Abrir(); });
        pausaMenu.onClick.AddListener(SalirAlMenu);
        finSiguiente.onClick.AddListener(SiguienteNivel);
        finRepetir.onClick.AddListener(Reiniciar);
        finMenu.onClick.AddListener(SalirAlMenu);
        gameOverReintentar.onClick.AddListener(Reiniciar);
        gameOverMenu.onClick.AddListener(SalirAlMenu);

        panelPausa.SetActive(false);
        panelFin.SetActive(false);
        panelGameOver.SetActive(false);
        panelOpciones.gameObject.SetActive(false);
    }

    void Start()
    {
        AudioJuego.Musica(musica);
        ActualizarHUD();
    }

    void OnDestroy()
    {
        if (Actual == this) Actual = null;
    }

    void Update()
    {
        var k = Keyboard.current;
        bool teclaPausa = k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame);
        if (teclaPausa)
        {
            if (panelOpciones.gameObject.activeSelf) panelOpciones.Cerrar();
            else if (Estado == EstadoNivel.Jugando) Pausar();
            else if (Estado == EstadoNivel.Pausado) Reanudar();
        }
        if (Estado == EstadoNivel.Jugando)
        {
            Tiempo += Time.deltaTime;
            ActualizarHUD();
        }
    }

    public void SumarPuntos(int puntos, Vector3 pos)
    {
        Puntaje = Mathf.Max(0, Puntaje + puntos);
        if (puntos >= 0) Efectos.TextoFlotante(pos + Vector3.up * 0.4f, "+" + puntos, new Color(1f, 0.95f, 0.55f));
        else Efectos.TextoFlotante(pos + Vector3.up * 0.4f, puntos.ToString(), new Color(1f, 0.5f, 0.5f));
        ActualizarHUD();
    }

    /// <summary>Suma puntos sin texto en el mundo (por ejemplo, desde la interfaz del puzzle).</summary>
    public void SumarPuntos(int puntos)
    {
        Puntaje = Mathf.Max(0, Puntaje + puntos);
        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        if (textoPuntaje != null) textoPuntaje.text = "Puntaje: " + Puntaje;
        // En el Nivel 3 el tiempo no se muestra mientras se juega (solo al final, como dato)
        if (textoTiempo != null) textoTiempo.text = FormatoTiempo(Tiempo);
        if (textoGotas != null) textoGotas.text = Gotas.ToString();
    }

    public static string FormatoTiempo(float t) => $"{(int)t / 60}:{(int)t % 60:00}";

    // ---------- estados ----------

    public void Pausar()
    {
        if (Estado != EstadoNivel.Jugando) return;
        Clic();
        Estado = EstadoNivel.Pausado;
        Time.timeScale = 0;
        panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        if (Estado != EstadoNivel.Pausado) return;
        Clic();
        Estado = EstadoNivel.Jugando;
        Time.timeScale = 1;
        panelPausa.SetActive(false);
        panelOpciones.gameObject.SetActive(false);
    }

    public void Reiniciar()
    {
        Clic();
        Escenas.Cargar(gameObject.scene.name);
    }

    public void SalirAlMenu()
    {
        Clic();
        Escenas.Cargar(Escenas.Menu);
    }

    public void SiguienteNivel()
    {
        Clic();
        Escenas.CargarNivel(numeroNivel + 1);
    }

    /// <summary>Victoria: guarda el progreso y muestra puntaje, tiempo y acceso al siguiente nivel.</summary>
    public void TerminarNivel(int bono, string mensaje)
    {
        if (Estado == EstadoNivel.FinNivel || Estado == EstadoNivel.GameOver) return;
        Estado = EstadoNivel.FinNivel;
        Puntaje += bono;
        bool record = Guardado.RegistrarPuntaje(numeroNivel, Puntaje);
        Guardado.Desbloquear(numeroNivel + 1);
        ActualizarHUD();

        finTitulo.text = numeroNivel == Guardado.TotalNiveles ? "¡El bosque despertó!" : "¡Nivel completado!";
        finPuntaje.text = $"Puntaje: {Puntaje}   (bono +{bono})";
        finTiempo.text = "Tiempo: " + FormatoTiempo(Tiempo);
        finMejor.text = record ? "¡Nuevo récord!" : "Mejor puntaje: " + Guardado.MejorPuntaje(numeroNivel);
        finMensaje.text = mensaje;
        bool haySiguiente = numeroNivel < Guardado.TotalNiveles;
        finSiguiente.gameObject.SetActive(haySiguiente);
        if (!haySiguiente)
            foreach (var b in new[] { finRepetir, finMenu })
            {
                var rt = (RectTransform)b.transform;
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, -230);
            }
        AlTerminar?.Invoke();
        panelFin.SetActive(true);
        AudioJuego.Reproducir(Sfx.Victoria);
    }

    /// <summary>Derrota: reintentar o volver al menú. El Nivel 1 nunca la activa (no hay forma de perder).</summary>
    public void PerderNivel(string mensaje)
    {
        if (Estado == EstadoNivel.FinNivel || Estado == EstadoNivel.GameOver) return;
        Estado = EstadoNivel.GameOver;
        Time.timeScale = 0;
        gameOverMensaje.text = mensaje;
        panelGameOver.SetActive(true);
        AudioJuego.Reproducir(Sfx.Error);
    }

    static void Clic() => AudioJuego.Reproducir(Sfx.Clic);
}
