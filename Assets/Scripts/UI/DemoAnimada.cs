using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Demostración animada (en bucle, como un video corto) de la pantalla de instrucciones del Nivel 2: una espora del
/// color correcto cae, Lumi le lanza una semilla y la revienta (+50); una espora del color que NO se debe atacar cae
/// a un lado y se deja pasar. Los colores cambian según la oleada.
/// </summary>
public class DemoAnimada : MonoBehaviour
{
    public RectTransform area;
    public Image lumi, esporaSi, esporaNo, semilla, mira;
    public Text etiquetaSi, etiquetaNo, puntos, marcaNo;
    public float ciclo = 4.2f;

    float t;

    public void Configurar(Color colorSi, string conceptoSi, Color colorNo, string conceptoNo)
    {
        esporaSi.color = colorSi;
        esporaNo.color = colorNo;
        etiquetaSi.text = conceptoSi;
        etiquetaNo.text = conceptoNo;
        t = 0;
    }

    void Update()
    {
        t = (t + Time.unscaledDeltaTime) % ciclo;
        float w = area.rect.width, h = area.rect.height;
        Vector2 posLumi = new Vector2(0, -h / 2 + 70);
        lumi.rectTransform.anchoredPosition = posLumi;

        // Espora correcta: cae del lado izquierdo y la alcanza la semilla a los 1.6 s
        float caida = Mathf.Min(t, 1.6f);
        Vector2 posSi = new Vector2(-w * 0.25f + Mathf.Sin(t * 3f) * 18f, h / 2 - 50 - caida * 70f);
        bool reventada = t > 1.6f;
        esporaSi.rectTransform.anchoredPosition = posSi;
        float escala = reventada ? Mathf.Max(0, 1 - (t - 1.6f) * 6f) : 1;
        esporaSi.rectTransform.localScale = Vector3.one * escala;
        etiquetaSi.rectTransform.anchoredPosition = posSi + new Vector2(0, 62);
        etiquetaSi.gameObject.SetActive(!reventada);

        // Mira sobre la espora correcta y semilla volando de Lumi hacia ella
        mira.rectTransform.anchoredPosition = posSi;
        mira.enabled = t > 0.6f && !reventada;
        semilla.enabled = t > 1.1f && !reventada;
        if (semilla.enabled)
        {
            float k = (t - 1.1f) / 0.5f;
            semilla.rectTransform.anchoredPosition = Vector2.Lerp(posLumi + new Vector2(0, 50), posSi, k);
        }
        puntos.enabled = reventada && t < 3f;
        puntos.rectTransform.anchoredPosition = posSi + new Vector2(0, 20 + (t - 1.6f) * 40f);

        // Espora del color equivocado: cae del lado derecho y se deja pasar
        Vector2 posNo = new Vector2(w * 0.25f + Mathf.Sin(t * 2.5f) * 18f, h / 2 - 40 - t * 75f);
        esporaNo.rectTransform.anchoredPosition = posNo;
        etiquetaNo.rectTransform.anchoredPosition = posNo + new Vector2(0, 62);
        marcaNo.rectTransform.anchoredPosition = posNo + new Vector2(0, -70);
        marcaNo.enabled = t > 0.8f;
    }
}
