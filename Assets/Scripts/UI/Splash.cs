using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Pantalla de inicio: el logotipo crece como un brote y luego pasa al menú (o antes con cualquier tecla).</summary>
public class Splash : MonoBehaviour
{
    public RectTransform logo;
    public CanvasGroup aviso;
    public float duracion = 4.5f;
    float t;
    bool saliendo;

    void Start()
    {
        // Acceso directo para pruebas y para la demostración: index.html?nivel=2 abre ese nivel
        string url = Application.absoluteURL ?? "";
        int i = url.IndexOf("nivel=", System.StringComparison.OrdinalIgnoreCase);
        if (i >= 0 && i + 6 < url.Length && int.TryParse(url.Substring(i + 6, 1), out int n) && n >= 1 && n <= Guardado.TotalNiveles)
        {
            saliendo = true;
            Escenas.CargarNivel(n);
            return;
        }
        logo.localScale = Vector3.zero;
        aviso.alpha = 0;
        AudioJuego.Musica(Tema.Menu);
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        // Crece con un pequeño rebote
        float s = t < 1.2f ? Rebote(t / 1.2f) : 1 + Mathf.Sin(t * 2f) * 0.015f;
        logo.localScale = Vector3.one * s;
        aviso.alpha = t > 1.5f ? 0.55f + Mathf.Sin(t * 4f) * 0.45f : 0;

        bool tecla = (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
                  || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
        if (!saliendo && (t > duracion || (t > 0.8f && tecla)))
        {
            saliendo = true;
            AudioJuego.Reproducir(Sfx.Clic);
            Escenas.Cargar(Escenas.Menu);
        }
    }

    static float Rebote(float x)
    {
        x = Mathf.Clamp01(x);
        float c1 = 1.70158f, c3 = c1 + 1;
        return 1 + c3 * Mathf.Pow(x - 1, 3) + c1 * Mathf.Pow(x - 1, 2);
    }
}
