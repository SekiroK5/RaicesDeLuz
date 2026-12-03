using UnityEngine;

/// <summary>
/// Semilla dorada secreta del Nivel 1. Está muy alta, encima de una flor dormida: solo se alcanza despertando la
/// flor y usando su impulso. Da puntos extra y cuenta para el contador de secretos de la pantalla final.
/// </summary>
public class SemillaSecreta : MonoBehaviour
{
    public int puntos = 100;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.GetComponent<ControlLumi>()) return;
        var nivel = ControladorNivel.Actual;
        if (nivel != null)
        {
            nivel.Secretos++;
            nivel.SumarPuntos(puntos, transform.position);
        }
        AudioJuego.Reproducir(Sfx.Acierto, 0.8f);
        AudioJuego.Reproducir(Sfx.Flor, 1.2f);
        Efectos.TextoFlotante(transform.position + Vector3.up * 0.8f, "¡Semilla secreta!", new Color(1f, 0.85f, 0.35f));
        Efectos.Estallido(transform.position, new Color(1f, 0.85f, 0.3f), new Color(1f, 1f, 0.75f), 45, 5f, 0.3f);
        Destroy(gameObject);
    }
}
