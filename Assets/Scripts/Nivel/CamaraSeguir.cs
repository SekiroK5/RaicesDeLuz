using UnityEngine;

/// <summary>Cámara que sigue a Lumi con suavidad, mira un poco hacia donde camina y no se sale del nivel.</summary>
public class CamaraSeguir : MonoBehaviour
{
    public Transform objetivo;
    public float suavidad = 5f;
    public float adelanto = 1.8f;
    public float alturaExtra = 1.6f;
    public float limiteIzquierdo = -5f;
    public float limiteDerecho = 200f;
    public float limiteInferior = 1.5f;
    public float limiteSuperior = 20f;
    float adelantoActual;
    float xAnterior;

    void Start()
    {
        if (objetivo != null) transform.position = Destino(0);
        xAnterior = objetivo != null ? objetivo.position.x : 0;
    }

    void LateUpdate()
    {
        if (objetivo == null) return;
        float dx = objetivo.position.x - xAnterior;
        xAnterior = objetivo.position.x;
        if (Mathf.Abs(dx) > 0.001f) adelantoActual = Mathf.Lerp(adelantoActual, Mathf.Sign(dx) * adelanto, Time.deltaTime * 2f);
        transform.position = Vector3.Lerp(transform.position, Destino(adelantoActual), Time.deltaTime * suavidad);
    }

    Vector3 Destino(float adel)
    {
        var cam = GetComponent<Camera>();
        float medioAncho = cam.orthographicSize * cam.aspect;
        float x = Mathf.Clamp(objetivo.position.x + adel, limiteIzquierdo + medioAncho, limiteDerecho - medioAncho);
        float y = Mathf.Clamp(objetivo.position.y + alturaExtra, limiteInferior, limiteSuperior);
        return new Vector3(x, y, -10);
    }
}
