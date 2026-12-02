using UnityEngine;

/// <summary>Semilla de luz que lanza Lumi: avanza en línea recta y se rompe al tocar un objetivo o al apagarse.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Proyectil : MonoBehaviour
{
    public float velocidad = 15f;
    public float duracion = 1.4f;
    float t;

    /// <summary>Semillas que siguen en el aire (para saber si todavía puede haber un acierto sin munición).</summary>
    public static int EnVuelo { get; private set; }

    public void Lanzar(Vector3 dir)
    {
        dir.Normalize();
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90);
        GetComponent<Rigidbody2D>().linearVelocity = dir * velocidad;
    }

    void OnEnable() => EnVuelo++;
    void OnDisable() => EnVuelo = Mathf.Max(0, EnVuelo - 1);

    void Update()
    {
        t += Time.deltaTime;
        if (t > duracion) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        var obj = otro.GetComponentInParent<Objetivo>();
        if (obj == null || !obj.Activo) return;
        obj.Impacto();
        Destroy(gameObject);
    }
}
