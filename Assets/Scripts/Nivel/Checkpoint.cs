using UnityEngine;

/// <summary>Brote que guarda el camino: al tocarlo se enciende y Lumi reaparece aquí si cae.</summary>
public class Checkpoint : MonoBehaviour
{
    public SpriteRenderer render;
    public Sprite apagado, encendido;
    public UnityEngine.Rendering.Universal.Light2D luz;
    public bool Activo { get; private set; }

    void Start()
    {
        render.sprite = apagado;
        if (luz != null) luz.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (Activo || !otro.GetComponent<ControlLumi>()) return;
        Activo = true;
        render.sprite = encendido;
        if (luz != null) luz.enabled = true;
        AudioJuego.Reproducir(Sfx.Brote);
        Efectos.Estallido(transform.position + Vector3.up * 0.6f, new Color(0.5f, 1f, 0.4f), new Color(1f, 1f, 0.6f), 25, 3f, 0.22f);
        var nivel = ControladorNivel.Actual;
        if (nivel != null)
        {
            nivel.PuntoReaparicion = transform.position + Vector3.up * 0.1f;
            nivel.SumarPuntos(5, transform.position + Vector3.up);
            nivel.AlActivarCheckpoint?.Invoke();
        }
    }
}
