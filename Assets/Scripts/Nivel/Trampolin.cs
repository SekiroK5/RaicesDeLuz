using UnityEngine;

/// <summary>Parte superior de una flor despierta: si Lumi cae encima, la impulsa hacia arriba.</summary>
public class Trampolin : MonoBehaviour
{
    public float fuerza = 19f;
    public Transform visual;

    void OnCollisionEnter2D(Collision2D c)
    {
        var lumi = c.collider.GetComponent<ControlLumi>();
        if (lumi == null) return;
        // Solo si cae desde arriba (los pies de Lumi están por encima de la superficie de la flor)
        if (lumi.transform.position.y >= transform.position.y - 0.1f)
        {
            lumi.Impulsar(fuerza);
            AudioJuego.Reproducir(Sfx.Trampolin, Random.Range(0.95f, 1.05f));
            if (visual != null) visual.localScale = new Vector3(1.25f, 0.75f, 1);
            Efectos.Estallido(transform.position, new Color(1f, 0.7f, 0.85f), new Color(1f, 1f, 0.7f), 12, 3f, 0.2f);
        }
    }

    void Update()
    {
        if (visual != null) visual.localScale = Vector3.Lerp(visual.localScale, Vector3.one, Time.deltaTime * 8f);
    }
}
