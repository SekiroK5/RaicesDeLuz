using UnityEngine;

/// <summary>
/// Cámara que sigue a Lumi con suavidad y mira un poco hacia donde camina. En vertical no sigue cada salto: se
/// acomoda a la altura donde Lumi aterriza, y solo la persigue si se acerca demasiado al borde de la pantalla.
/// Nunca se sale de los límites del nivel.
/// </summary>
public class CamaraSeguir : MonoBehaviour
{
    public Transform objetivo;
    public float suavidad = 5f;
    public float suavidadVertical = 3f;
    public float adelanto = 1.8f;
    public float alturaExtra = 1.6f;
    public float margenVertical = 2.6f;
    public float limiteIzquierdo = -5f;
    public float limiteDerecho = 200f;
    public float limiteInferior = 1.5f;
    public float limiteSuperior = 20f;

    Camera cam;
    ControlLumi lumi;
    float adelantoActual, xAnterior, yBase;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (objetivo == null) return;
        lumi = objetivo.GetComponent<ControlLumi>();
        xAnterior = objetivo.position.x;
        yBase = objetivo.position.y;
        transform.position = Destino(0);
    }

    void LateUpdate()
    {
        if (objetivo == null) return;
        float dx = objetivo.position.x - xAnterior;
        xAnterior = objetivo.position.x;
        if (Mathf.Abs(dx) > 0.001f) adelantoActual = Mathf.Lerp(adelantoActual, Mathf.Sign(dx) * adelanto, Time.deltaTime * 2f);

        // Altura de referencia: donde Lumi está parada, o donde esté si se aleja mucho de esa altura
        float y = objetivo.position.y;
        if (lumi == null || lumi.EnSuelo) yBase = y;
        else if (y > yBase + margenVertical) yBase = y - margenVertical;
        else if (y < yBase - margenVertical * 0.6f) yBase = y + margenVertical * 0.6f;

        var d = Destino(adelantoActual);
        var p = transform.position;
        p.x = Mathf.Lerp(p.x, d.x, Time.deltaTime * suavidad);
        // Si Lumi sube muy rápido (impulso de una flor), la cámara la alcanza antes de que quede detrás de la interfaz
        float vel = Mathf.Abs(d.y - p.y) > 1.5f ? suavidadVertical * 3.5f : suavidadVertical;
        p.y = Mathf.Lerp(p.y, d.y, Time.deltaTime * vel);
        p.z = -10;
        transform.position = p;
    }

    Vector3 Destino(float adel)
    {
        float medioAncho = cam.orthographicSize * cam.aspect;
        float x = Mathf.Clamp(objetivo.position.x + adel, limiteIzquierdo + medioAncho, limiteDerecho - medioAncho);
        float y = Mathf.Clamp(yBase + alturaExtra, limiteInferior, limiteSuperior);
        return new Vector3(x, y, -10);
    }
}
