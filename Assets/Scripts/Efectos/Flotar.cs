using UnityEngine;

/// <summary>Movimiento suave de sube y baja, con pulso de escala opcional (rocío, flecha, logotipo).</summary>
public class Flotar : MonoBehaviour
{
    public float altura = 0.12f;
    public float velocidad = 2.2f;
    public float pulso = 0f;
    public bool tiempoReal;
    Vector3 inicio, escala;
    float desfase;

    void Start()
    {
        inicio = transform.localPosition;
        escala = transform.localScale;
        desfase = Random.value * 6f;
    }

    void Update()
    {
        float t = (tiempoReal ? Time.unscaledTime : Time.time) * velocidad + desfase;
        transform.localPosition = inicio + Vector3.up * Mathf.Sin(t) * altura;
        if (pulso > 0) transform.localScale = escala * (1 + Mathf.Sin(t * 1.3f) * pulso);
    }
}
