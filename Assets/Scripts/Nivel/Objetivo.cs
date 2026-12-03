using UnityEngine;
using UnityEngine.UI;

public enum Comportamiento { CaerZigzag, Patrullar, Saltar }

/// <summary>
/// Enemigo del Nivel 2 (espora, oruga u hongo de la Marchitez) que lleva un concepto escrito. Cada tipo tiene su
/// movimiento programado: la espora cae en zigzag, la oruga patrulla una plataforma y el hongo da saltos.
/// Su color indica su facción (lo que la planta absorbe, lo que produce, contaminación, partes de la hoja u otras
/// partes). Si es una espora CORRECTA y toca el suelo, Lumi pierde una hoja de vida.
/// </summary>
public class Objetivo : MonoBehaviour
{
    public SpriteRenderer render;
    public Text etiqueta;
    public Image fondoEtiqueta;
    public Comportamiento comportamiento;

    public string Concepto { get; private set; }
    public bool Correcto { get; private set; }
    public bool Activo { get; private set; } = true;

    Nivel2Plaga nivel;
    float velocidad, tiempo, vida, xInicio, yInicio, limiteIzq, limiteDer, direccion = 1, ySuelo;
    float vy;

    public void Iniciar(Nivel2Plaga n, string concepto, bool correcto, Color color, float vel, float limIzq, float limDer, float suelo)
    {
        // El sprite es gris: al teñirlo toma el color de su facción
        render.color = Color.Lerp(color, Color.white, 0.15f);
        if (fondoEtiqueta != null) fondoEtiqueta.color = Color.Lerp(color, Color.white, 0.55f);
        nivel = n;
        Concepto = concepto;
        Correcto = correcto;
        velocidad = vel;
        limiteIzq = limIzq;
        limiteDer = limDer;
        ySuelo = suelo;
        if (etiqueta != null) etiqueta.text = concepto;
        xInicio = transform.position.x;
        yInicio = transform.position.y;
        direccion = Random.value < 0.5f ? -1 : 1;
        vida = comportamiento == Comportamiento.CaerZigzag ? 30f : 9f + Random.value * 3f;
    }

    void Update()
    {
        if (!Activo || nivel == null || !nivel.Jugando) return;
        tiempo += Time.deltaTime;
        var p = transform.position;
        switch (comportamiento)
        {
            case Comportamiento.CaerZigzag:
                p.y -= velocidad * Time.deltaTime;
                p.x = xInicio + Mathf.Sin(tiempo * 1.8f) * 1.6f;
                render.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(tiempo * 3f) * 12f);
                if (p.y <= ySuelo + 0.4f) { Escapar(); return; }
                break;

            case Comportamiento.Patrullar:
                p.x += direccion * velocidad * Time.deltaTime;
                if (p.x < limiteIzq) { p.x = limiteIzq; direccion = 1; }
                if (p.x > limiteDer) { p.x = limiteDer; direccion = -1; }
                render.flipX = direccion < 0;
                render.transform.localScale = new Vector3(1 + Mathf.Sin(tiempo * 10f) * 0.05f, 1 - Mathf.Sin(tiempo * 10f) * 0.05f, 1);
                if (tiempo > vida) { Escapar(); return; }
                break;

            case Comportamiento.Saltar:
                vy -= 22f * Time.deltaTime;
                p.y += vy * Time.deltaTime;
                p.x += direccion * velocidad * 0.6f * Time.deltaTime;
                if (p.x < limiteIzq || p.x > limiteDer) direccion = -direccion;
                if (p.y <= yInicio) { p.y = yInicio; vy = 9f + Random.value * 3f; }
                if (tiempo > vida) { Escapar(); return; }
                break;
        }
        transform.position = p;
    }

    /// <summary>Lo llama el proyectil al tocarlo.</summary>
    public void Impacto()
    {
        if (!Activo) return;
        Activo = false;
        nivel.Impacto(this);
        Destroy(gameObject);
    }

    void Escapar()
    {
        Activo = false;
        nivel.Escapo(this);
        Efectos.Estallido(transform.position, new Color(0.5f, 0.45f, 0.6f), new Color(0.7f, 0.6f, 0.8f), 12, 2f, 0.2f);
        Destroy(gameObject);
    }
}
