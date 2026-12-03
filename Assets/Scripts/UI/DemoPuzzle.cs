using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Demostración animada (en bucle) del Nivel 3: el cursor arrastra una pieza a su casilla, la gira con clic derecho
/// y presiona "Enviar savia"; la savia de luz pasa y la casilla se pone verde.
/// </summary>
public class DemoPuzzle : MonoBehaviour
{
    public RectTransform pieza, conducto, cursor, boton;
    public Image marco, imagenConducto, union;
    public Text rotulo;
    public Vector2 posBandeja, posCasilla;
    public float ciclo = 7f;

    float t;
    static readonly Color Normal = new Color(0.75f, 0.6f, 0.4f, 0.95f), Verde = new Color(0.6f, 1f, 0.45f);
    static readonly Color Tubo = new Color(0.9f, 0.68f, 0.42f), TuboVerde = new Color(0.75f, 1f, 0.45f);

    void Update()
    {
        t = (t + Time.unscaledDeltaTime) % ciclo;
        Vector2 posBoton = boton.anchoredPosition;
        bool lista = t > 4.4f;

        // 1. Arrastrar
        float k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.6f, 1.8f, t));
        pieza.anchoredPosition = Vector2.Lerp(posBandeja, posCasilla, k);
        // 2. Girar
        float giro = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(2.3f, 2.7f, t));
        conducto.localRotation = Quaternion.Euler(0, 0, -90 * giro);
        // Cursor: va a la pieza, la arrastra, la gira y después presiona el botón
        Vector2 c;
        if (t < 0.6f) c = Vector2.Lerp(posBandeja + new Vector2(80, -80), posBandeja, t / 0.6f);
        else if (t < 3.0f) c = pieza.anchoredPosition;
        else c = Vector2.Lerp(posCasilla, posBoton, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(3.0f, 3.8f, t)));
        cursor.anchoredPosition = c + new Vector2(20, -24);
        boton.localScale = Vector3.one * (t > 3.9f && t < 4.2f ? 0.92f : 1f);

        // 3. La savia pasa
        marco.color = lista ? Verde : Normal;
        imagenConducto.color = lista ? TuboVerde : Tubo;
        union.color = lista ? TuboVerde : new Color(0.45f, 0.3f, 0.2f);

        rotulo.text = t < 2.1f ? "1. Arrastra la pieza a su casilla"
                    : t < 3.0f ? "2. Clic derecho (o R) para girarla"
                    : t < 4.4f ? "3. Presiona «Enviar savia»"
                    : "¡La savia pasa! Si algo falla, te doy una pista";
    }
}
