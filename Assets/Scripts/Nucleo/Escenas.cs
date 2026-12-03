using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Nombres de las escenas y cambio de escena con fundido a negro. El fundido vive en un objeto que no se destruye
/// al cambiar de escena.
/// </summary>
public class Escenas : MonoBehaviour
{
    public const string Splash = "Splash";
    public const string Menu = "MenuPrincipal";
    public const string Proximamente = "Proximamente";

    static Escenas instancia;
    CanvasGroup fundido;
    bool cambiando;

    /// <summary>Modo de prueba para la demostración: se activa con ?prueba=1 en la dirección de la versión web.</summary>
    public static bool ModoPrueba => (Application.absoluteURL ?? "").Contains("prueba=1");

    public static string EscenaDeNivel(int nivel)
    {
        string nombre = "Nivel" + nivel;
        return Application.CanStreamedLevelBeLoaded(nombre) ? nombre : Proximamente;
    }

    public static void Cargar(string escena)
    {
        Instancia.StartCoroutine(Instancia.CambiarA(escena));
    }

    public static void CargarNivel(int nivel) => Cargar(EscenaDeNivel(nivel));

    static Escenas Instancia
    {
        get
        {
            if (instancia == null)
            {
                var go = new GameObject("Escenas");
                DontDestroyOnLoad(go);
                instancia = go.AddComponent<Escenas>();
                instancia.CrearFundido();
            }
            return instancia;
        }
    }

    void CrearFundido()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        fundido = gameObject.AddComponent<CanvasGroup>();
        fundido.alpha = 0;
        fundido.blocksRaycasts = false;
        var negro = new GameObject("Negro", typeof(RectTransform), typeof(Image));
        negro.transform.SetParent(transform, false);
        var rt = (RectTransform)negro.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        negro.GetComponent<Image>().color = new Color(0.05f, 0.04f, 0.09f, 1);
    }

    IEnumerator CambiarA(string escena)
    {
        if (cambiando) yield break;
        cambiando = true;
        fundido.blocksRaycasts = true;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / 0.35f) { fundido.alpha = t; yield return null; }
        fundido.alpha = 1;
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync(escena);
        for (float t = 1; t > 0; t -= Time.unscaledDeltaTime / 0.4f) { fundido.alpha = t; yield return null; }
        fundido.alpha = 0;
        fundido.blocksRaycasts = false;
        cambiando = false;
    }
}
