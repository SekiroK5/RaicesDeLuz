using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cuadro de diálogo del Abuelo Ceiba con su retrato. El texto aparece letra por letra y se oculta solo después de un
/// rato; no hace falta presionar nada, para que el tutorial avance con lo que hace el jugador.
/// </summary>
public class DialogoCeiba : MonoBehaviour
{
    public CanvasGroup grupo;
    public Text texto;
    public Text nombre;
    public RectTransform retrato;

    Coroutine actual;
    string ultimo;

    void Awake() => grupo.alpha = 0;

    /// <param name="duracion">Segundos visible después de escribirse; 0 = se queda hasta el siguiente mensaje.</param>
    public void Decir(string mensaje, float duracion = 0)
    {
        if (mensaje == ultimo && grupo.alpha > 0.5f) return;
        ultimo = mensaje;
        if (actual != null) StopCoroutine(actual);
        actual = StartCoroutine(Escribir(mensaje, duracion));
    }

    public void Ocultar()
    {
        if (actual != null) StopCoroutine(actual);
        actual = StartCoroutine(Desvanecer());
    }

    IEnumerator Escribir(string mensaje, float duracion)
    {
        texto.text = "";
        for (float t = grupo.alpha; t < 1; t += Time.unscaledDeltaTime * 5) { grupo.alpha = t; yield return null; }
        grupo.alpha = 1;
        for (int i = 1; i <= mensaje.Length; i++)
        {
            texto.text = mensaje.Substring(0, i);
            if (i % 3 == 0 && !char.IsWhiteSpace(mensaje[i - 1])) AudioJuego.Reproducir(Sfx.Dialogo, Random.Range(0.9f, 1.15f));
            if (retrato != null) retrato.localScale = Vector3.one * (1 + Mathf.Sin(i * 0.9f) * 0.02f);
            yield return new WaitForSecondsRealtime(0.022f);
        }
        if (retrato != null) retrato.localScale = Vector3.one;
        if (duracion > 0)
        {
            yield return new WaitForSecondsRealtime(duracion);
            yield return Desvanecer();
        }
    }

    IEnumerator Desvanecer()
    {
        for (float t = grupo.alpha; t > 0; t -= Time.unscaledDeltaTime * 3) { grupo.alpha = t; yield return null; }
        grupo.alpha = 0;
        ultimo = null;
    }
}
