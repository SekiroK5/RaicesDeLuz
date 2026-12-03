using System.Collections;
using UnityEngine;

/// <summary>
/// Raíces del Abuelo Ceiba (meta del Nivel 1). Si Lumi llega con suficiente rocío, el Ceiba despierta: cambia de
/// dormido a florecido, suelta polen dorado y se termina el nivel.
/// </summary>
public class MetaCeiba : MonoBehaviour
{
    public int gotasNecesarias = 10;
    public int totalSecretos = 2;
    public SpriteRenderer arbol;
    public Sprite dormido, despierto;
    public UnityEngine.Rendering.Universal.Light2D luz;
    public TutorialNivel1 tutorial;
    public ParticleSystem polen;

    bool terminado;
    float ultimoAviso = -10;

    void Start()
    {
        arbol.sprite = dormido;
        if (luz != null) luz.intensity = 0.2f;
        if (polen != null) polen.Stop();
    }

    void OnTriggerEnter2D(Collider2D otro) => Revisar(otro);
    void OnTriggerStay2D(Collider2D otro) => Revisar(otro);

    void Revisar(Collider2D otro)
    {
        if (terminado) return;
        var lumi = otro.GetComponent<ControlLumi>();
        var nivel = ControladorNivel.Actual;
        if (lumi == null || nivel == null) return;
        if (nivel.Gotas < gotasNecesarias)
        {
            if (Time.time - ultimoAviso > 6f)
            {
                ultimoAviso = Time.time;
                tutorial?.Decir($"Gracias por venir, Lumi… pero aún me falta agua. Llevas {nivel.Gotas} de {gotasNecesarias} gotas: búscalas en el camino.", 5f);
            }
            return;
        }
        terminado = true;
        StartCoroutine(Despertar(lumi, nivel));
    }

    IEnumerator Despertar(ControlLumi lumi, ControladorNivel nivel)
    {
        lumi.Celebrar();
        tutorial?.Completar();
        AudioJuego.Reproducir(Sfx.Flor);
        for (int i = 0; i < 4; i++)
        {
            Efectos.Estallido(arbol.transform.position + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(1f, 5f)),
                new Color(1f, 0.85f, 0.4f), new Color(1f, 0.6f, 0.8f), 30, 4f, 0.3f);
            yield return new WaitForSeconds(0.2f);
        }
        arbol.sprite = despierto;
        if (polen != null) polen.Play();
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            if (luz != null) luz.intensity = Mathf.Lerp(0.2f, 1.6f, t);
            yield return null;
        }
        tutorial?.Decir("¡Ahhh… siento el agua en mis raíces! Gracias, Lumi. Pero sin luz no puedo despertar del todo… la Marchitez sigue robándola.", 0);
        yield return new WaitForSeconds(3.5f);
        int bono = 200 + Mathf.Max(0, 300 - Mathf.RoundToInt(nivel.Tiempo));
        nivel.TerminarNivel(bono, $"Semillas secretas: {nivel.Secretos} de {totalSecretos}. Aprendiste que las plantas necesitan agua y luz para vivir. En el siguiente nivel, la Marchitez intentará engañarte.");
    }
}
