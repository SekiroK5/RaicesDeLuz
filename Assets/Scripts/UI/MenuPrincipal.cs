using UnityEngine;
using UnityEngine.UI;

/// <summary>Menú principal: Jugar, Continuar, Opciones, Créditos y Salir.</summary>
public class MenuPrincipal : MonoBehaviour
{
    public Button jugar, continuar, opciones, creditos, salir;
    public Text textoContinuar;
    public PanelOpciones panelOpciones;
    public GameObject panelCreditos;
    public Button cerrarCreditos;

    void Awake()
    {
        Time.timeScale = 1;
        jugar.onClick.AddListener(() => { Clic(); Guardado.IniciarPartida(); Escenas.CargarNivel(1); });
        continuar.onClick.AddListener(() => { Clic(); Escenas.CargarNivel(Guardado.NivelDesbloqueado); });
        opciones.onClick.AddListener(() => { Clic(); panelOpciones.Abrir(); });
        creditos.onClick.AddListener(() => { Clic(); panelCreditos.SetActive(true); });
        cerrarCreditos.onClick.AddListener(() => { Clic(); panelCreditos.SetActive(false); });
        salir.onClick.AddListener(Salir);

        // Continuar solo si ya hay partida guardada; muestra a qué nivel lleva
        continuar.interactable = Guardado.HayPartida;
        if (Guardado.HayPartida) textoContinuar.text = "Continuar (Nivel " + Guardado.NivelDesbloqueado + ")";
        panelOpciones.gameObject.SetActive(false);
        panelCreditos.SetActive(false);
    }

    void Start() => AudioJuego.Musica(Tema.Menu);

    void Salir()
    {
        Clic();
#if UNITY_WEBGL && !UNITY_EDITOR
        // Una página web no puede cerrarse a sí misma: se regresa a la pantalla de inicio
        Escenas.Cargar(Escenas.Splash);
#elif UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    static void Clic() => AudioJuego.Reproducir(Sfx.Clic);
}
