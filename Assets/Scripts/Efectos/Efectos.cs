using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Partículas y textos flotantes. Hay uno por escena (lo crea el constructor de escenas) con el material de
/// partículas, la fuente y el sprite de partícula.
/// </summary>
public class Efectos : MonoBehaviour
{
    public Material materialParticula;
    public Font fuente;

    static Efectos instancia;

    void Awake() => instancia = this;

    /// <summary>Configura un sistema de partículas. Se usa en el juego y también desde el editor.</summary>
    public static ParticleSystem Configurar(ParticleSystem ps, Material mat, Color colorA, Color colorB, float vida,
        float velocidad, float tamano, float gravedad, bool bucle, float porSegundo, int rafaga, float radio, int orden)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = bucle;
        main.duration = bucle ? 5f : 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(vida * 0.6f, vida);
        main.startSpeed = new ParticleSystem.MinMaxCurve(velocidad * 0.4f, velocidad);
        main.startSize = new ParticleSystem.MinMaxCurve(tamano * 0.5f, tamano);
        main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
        main.gravityModifier = gravedad;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 200;
        main.playOnAwake = true;

        var em = ps.emission;
        em.rateOverTime = porSegundo;
        em.SetBursts(rafaga > 0 ? new[] { new ParticleSystem.Burst(0, (short)rafaga) } : new ParticleSystem.Burst[0]);

        var sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Circle;
        sh.radius = radio;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                  new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.15f), new GradientAlphaKey(1, 0.6f), new GradientAlphaKey(0, 1) });
        col.color = g;

        var sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, 0.3f));

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        r.sortingOrder = orden;
        return ps;
    }

    /// <summary>Ráfaga de partículas que se destruye sola.</summary>
    public static void Estallido(Vector3 pos, Color a, Color b, int cantidad = 20, float velocidad = 3f, float tamano = 0.25f)
    {
        if (instancia == null) return;
        var go = new GameObject("Estallido");
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        Configurar(ps, instancia.materialParticula, a, b, 0.9f, velocidad, tamano, 0.3f, false, 0, cantidad, 0.2f, 30);
        ps.Play();
        Destroy(go, 2f);
    }

    /// <summary>Texto que sube y se desvanece (por ejemplo "+10").</summary>
    public static void TextoFlotante(Vector3 pos, string texto, Color color)
    {
        if (instancia == null || instancia.fuente == null) return;
        var go = new GameObject("TextoFlotante", typeof(Canvas));
        go.transform.position = pos;
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 40;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(300, 80);
        rt.localScale = Vector3.one * 0.01f;
        var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
        t.transform.SetParent(go.transform, false);
        var trt = (RectTransform)t.transform;
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = trt.offsetMax = Vector2.zero;
        t.font = instancia.fuente; t.fontSize = 48; t.alignment = TextAnchor.MiddleCenter; t.color = color; t.text = texto;
        t.GetComponent<Outline>().effectColor = new Color(0, 0, 0, 0.8f);
        t.GetComponent<Outline>().effectDistance = new Vector2(3, -3);
        go.AddComponent<Desvanecer>().texto = t;
    }

    class Desvanecer : MonoBehaviour
    {
        public Text texto;
        float t;
        void Update()
        {
            t += Time.deltaTime;
            transform.position += Vector3.up * Time.deltaTime * 1.2f;
            var c = texto.color; c.a = 1 - Mathf.Clamp01((t - 0.4f) / 0.6f); texto.color = c;
            if (t > 1f) Destroy(gameObject);
        }
    }
}
