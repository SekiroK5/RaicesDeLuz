using UnityEngine;

/// <summary>
/// Charco o caída: regresa a Lumi al último brote. En el Nivel 1 no quita puntos ni vidas (margen de error alto).
/// </summary>
public class ZonaCaida : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D otro)
    {
        var lumi = otro.GetComponent<ControlLumi>();
        if (lumi == null) return;
        AudioJuego.Reproducir(Sfx.Caida);
        Efectos.Estallido(lumi.transform.position, new Color(0.3f, 0.35f, 0.4f), new Color(0.5f, 0.6f, 0.7f), 15, 3f, 0.25f);
        var nivel = ControladorNivel.Actual;
        if (nivel != null)
        {
            nivel.Caidas++;
            lumi.Reaparecer(nivel.PuntoReaparicion);
            nivel.AlCaer?.Invoke();
        }
    }
}
