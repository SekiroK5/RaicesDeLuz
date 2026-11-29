using System.Collections;
using UnityEngine;

/// <summary>
/// Flor dormida por la Marchitez. Con E se despierta (dormida → media → abierta), suma puntos y se vuelve un
/// trampolín que impulsa a Lumi hacia arriba.
/// </summary>
public class FlorDormida : Interactuable
{
    public SpriteRenderer render;
    public Sprite dormida, media, abierta;
    public GameObject trampolin;
    public UnityEngine.Rendering.Universal.Light2D luz;
    public int puntos = 25;

    public bool Despierta { get; private set; }
    public override bool PuedeInteractuar => !Despierta;

    protected override void Start()
    {
        base.Start();
        render.sprite = dormida;
        if (trampolin != null) trampolin.SetActive(false);
        if (luz != null) luz.intensity = 0;
    }

    public override void Interactuar(ControlLumi lumi)
    {
        if (Despierta) return;
        Despierta = true;
        MostrarAviso(false);
        StartCoroutine(Abrir());
    }

    IEnumerator Abrir()
    {
        AudioJuego.Reproducir(Sfx.Flor);
        render.sprite = media;
        Efectos.Estallido(transform.position + Vector3.up * 0.5f, new Color(1f, 0.6f, 0.8f), new Color(1f, 0.95f, 0.6f), 18, 2.5f, 0.22f);
        yield return new WaitForSeconds(0.25f);
        render.sprite = abierta;
        Efectos.Estallido(transform.position + Vector3.up * 0.7f, new Color(1f, 0.55f, 0.8f), new Color(1f, 0.9f, 0.5f), 35, 4f, 0.28f);
        var nivel = ControladorNivel.Actual;
        if (nivel != null) { nivel.Flores++; nivel.SumarPuntos(puntos, transform.position + Vector3.up); }
        if (trampolin != null) trampolin.SetActive(true);
        for (float t = 0; t < 1; t += Time.deltaTime * 2)
        {
            if (luz != null) luz.intensity = t * 1.1f;
            render.transform.localScale = Vector3.one * (1 + Mathf.Sin(t * Mathf.PI) * 0.25f);
            yield return null;
        }
        render.transform.localScale = Vector3.one;
    }
}
