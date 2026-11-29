using UnityEngine;

/// <summary>
/// Capa de fondo que se mueve más lento que la cámara para dar profundidad. Las copias de la capa se ponen una junto
/// a otra (alternando espejo) y se recorren cuando la cámara avanza, así el fondo nunca se acaba.
/// </summary>
public class Parallax : MonoBehaviour
{
    [Range(0, 1)] public float factor = 0.8f;
    public float factorVertical = 0.9f;
    public float anchoCopia = 20f;
    Transform cam;
    Vector3 inicioCapa, inicioCam;

    void Start()
    {
        cam = Camera.main.transform;
        inicioCapa = transform.position;
        inicioCam = cam.position;
    }

    void LateUpdate()
    {
        Vector3 d = cam.position - inicioCam;
        var p = inicioCapa + new Vector3(d.x * factor, d.y * factorVertical, 0);
        // Recorre las copias para que siempre haya fondo alrededor de la cámara
        float desfase = cam.position.x - p.x;
        float vueltas = Mathf.Round(desfase / (anchoCopia * 2));
        p.x += vueltas * anchoCopia * 2;
        transform.position = p;
    }
}
