using UnityEngine;

/// <summary>Gota de rocío: al tocarla suma puntos, suena y suelta partículas azules.</summary>
public class Rocio : MonoBehaviour
{
    public int puntos = 10;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.GetComponent<ControlLumi>()) return;
        var nivel = ControladorNivel.Actual;
        if (nivel != null)
        {
            nivel.Gotas++;
            nivel.SumarPuntos(puntos, transform.position);
        }
        AudioJuego.Reproducir(Sfx.Rocio, 1f + Mathf.Min(nivel != null ? nivel.Gotas : 0, 12) * 0.02f);
        Efectos.Estallido(transform.position, new Color(0.5f, 0.85f, 1f), new Color(0.85f, 1f, 1f), 22, 3.5f, 0.22f);
        Destroy(gameObject);
    }
}
