using UnityEngine;

/// <summary>Flecha dorada que flota sobre el objetivo de la misión actual.</summary>
public class IndicadorObjetivo : MonoBehaviour
{
    public SpriteRenderer render;
    public Vector3 desplazamiento = new Vector3(0, 1.4f, 0);
    Transform objetivo;

    public void Apuntar(Transform t)
    {
        objetivo = t;
        render.enabled = t != null;
    }

    void LateUpdate()
    {
        if (objetivo == null) { render.enabled = false; return; }
        transform.position = objetivo.position + desplazamiento + Vector3.up * Mathf.Sin(Time.time * 5f) * 0.15f;
    }
}
