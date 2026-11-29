using UnityEngine;

/// <summary>Animación cuadro por cuadro con arreglos de sprites (los cuadros recortados de las hojas de Flow).</summary>
public class AnimadorSprites : MonoBehaviour
{
    [System.Serializable]
    public class Animacion
    {
        public string nombre;
        public Sprite[] cuadros;
        public float fps = 8;
        public bool bucle = true;
    }

    public SpriteRenderer render;
    public Animacion[] animaciones;
    public bool tiempoReal;

    Animacion actual;
    float tiempo;

    public string Actual => actual != null ? actual.nombre : "";
    public bool Termino => actual != null && !actual.bucle && tiempo * actual.fps >= actual.cuadros.Length;

    void Awake()
    {
        if (render == null) render = GetComponent<SpriteRenderer>();
        if (animaciones != null && animaciones.Length > 0) Reproducir(animaciones[0].nombre);
    }

    public void Reproducir(string nombre, bool reiniciar = false)
    {
        if (!reiniciar && actual != null && actual.nombre == nombre) return;
        foreach (var a in animaciones)
            if (a.nombre == nombre) { actual = a; tiempo = 0; Mostrar(); return; }
    }

    /// <summary>Muestra un cuadro fijo de una animación (por ejemplo, el cuadro de "cayendo" del salto).</summary>
    public void Fijar(string nombre, int cuadro)
    {
        foreach (var a in animaciones)
            if (a.nombre == nombre)
            {
                actual = a;
                tiempo = 0;
                render.sprite = a.cuadros[Mathf.Clamp(cuadro, 0, a.cuadros.Length - 1)];
                actual = null;
                return;
            }
    }

    void Update()
    {
        if (actual == null) return;
        tiempo += tiempoReal ? Time.unscaledDeltaTime : Time.deltaTime;
        Mostrar();
    }

    void Mostrar()
    {
        if (actual == null || actual.cuadros == null || actual.cuadros.Length == 0) return;
        int i = (int)(tiempo * actual.fps);
        i = actual.bucle ? i % actual.cuadros.Length : Mathf.Min(i, actual.cuadros.Length - 1);
        render.sprite = actual.cuadros[i];
    }
}
