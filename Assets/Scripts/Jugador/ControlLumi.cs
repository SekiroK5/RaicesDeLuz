using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controles de Lumi (los mismos en los tres niveles): A/D o flechas para moverse, Espacio/W/↑ para saltar y E para
/// interactuar. El salto es más alto si se mantiene la tecla, y perdona un poco: se puede saltar justo después de
/// dejar el suelo (coyote time) y presionar un instante antes de caer (búfer).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ControlLumi : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 6.5f;
    public float aceleracion = 60f;
    public float fuerzaSalto = 13.5f;
    public float tiempoCoyote = 0.12f;
    public float tiempoBufer = 0.14f;

    [Header("Referencias")]
    public AnimadorSprites animador;
    public Transform visual;
    public LayerMask capaSuelo;
    public Vector2 tamanoPies = new Vector2(0.55f, 0.12f);
    public float radioInteraccion = 1.4f;

    public bool Bloqueado { get; set; }
    public bool EnSuelo { get; private set; }
    public Collider2D SueloActual { get; private set; }
    public int Saltos { get; private set; }
    public float Recorrido { get; private set; }

    Rigidbody2D rb;
    float ultimoSuelo = -10, ultimoSalto = -10;
    bool mirandoIzquierda, estabaEnSuelo, saltando;
    float xAnterior;
    Interactuable cercano;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        xAnterior = transform.position.x;
    }

    void Update()
    {
        var k = Keyboard.current;
        float eje = 0;
        bool saltoPresionado = false, saltoSostenido = false, interactuar = false;
        if (k != null && !Bloqueado && Time.timeScale > 0)
        {
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) eje -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) eje += 1;
            saltoPresionado = k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame;
            saltoSostenido = k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed;
            interactuar = k.eKey.wasPressedThisFrame;
        }

        // Suelo
        Vector2 pies = (Vector2)transform.position + Vector2.up * 0.02f;
        SueloActual = Physics2D.OverlapBox(pies, tamanoPies, 0, capaSuelo);
        EnSuelo = SueloActual != null && rb.linearVelocity.y <= 0.1f;
        if (EnSuelo) { ultimoSuelo = Time.time; saltando = false; }
        if (saltoPresionado) ultimoSalto = Time.time;

        // Salto con coyote time y búfer
        if (Time.time - ultimoSalto <= tiempoBufer && Time.time - ultimoSuelo <= tiempoCoyote)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
            ultimoSalto = ultimoSuelo = -10;
            saltando = true;
            Saltos++;
            AudioJuego.Reproducir(Sfx.Salto, Random.Range(0.95f, 1.08f));
            Estirar(0.8f, 1.2f);
        }
        // Salto variable: si suelta la tecla, sube menos
        if (saltando && !saltoSostenido && rb.linearVelocity.y > 0)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);

        // Movimiento horizontal con aceleración
        float objetivo = eje * velocidad;
        float vx = Mathf.MoveTowards(rb.linearVelocity.x, objetivo, aceleracion * Time.deltaTime);
        rb.linearVelocity = new Vector2(vx, Mathf.Max(rb.linearVelocity.y, -20f));
        if (eje != 0) mirandoIzquierda = eje < 0;

        Recorrido += Mathf.Abs(transform.position.x - xAnterior);
        xAnterior = transform.position.x;

        // Aterrizaje
        if (EnSuelo && !estabaEnSuelo)
        {
            Estirar(1.25f, 0.8f);
            Efectos.Estallido(transform.position, new Color(0.8f, 0.75f, 0.6f, 0.7f), new Color(0.6f, 0.9f, 0.5f, 0.6f), 6, 1.5f, 0.18f);
        }
        estabaEnSuelo = EnSuelo;

        BuscarInteractuable();
        if (interactuar && cercano != null) cercano.Interactuar(this);

        Animar(eje);
        RecuperarEscala();
    }

    void BuscarInteractuable()
    {
        Interactuable mejor = null;
        float mejorDist = radioInteraccion;
        foreach (var i in Interactuable.Todos)
        {
            if (!i.PuedeInteractuar) continue;
            float d = Vector2.Distance(i.transform.position, transform.position + Vector3.up * 0.6f);
            if (d < mejorDist) { mejorDist = d; mejor = i; }
        }
        if (mejor != cercano)
        {
            if (cercano != null) cercano.MostrarAviso(false);
            cercano = mejor;
            if (cercano != null) cercano.MostrarAviso(true);
        }
    }

    /// <summary>Segundos que dura la animación de lanzar sin que el movimiento la interrumpa (Nivel 2).</summary>
    public float Lanzando { get; set; }

    void Animar(float eje)
    {
        if (animador == null) return;
        if (Lanzando > 0) { Lanzando -= Time.deltaTime; return; }
        animador.render.flipX = mirandoIzquierda;
        if (Bloqueado && animador.Actual == "feliz") return;
        if (!EnSuelo)
        {
            float vy = rb.linearVelocity.y;
            animador.Fijar("salto", vy > 4f ? 1 : vy > -2f ? 2 : 3);
        }
        else if (Mathf.Abs(rb.linearVelocity.x) > 0.3f && eje != 0) animador.Reproducir("caminar");
        else animador.Reproducir("reposo");
    }

    void Estirar(float x, float y)
    {
        if (visual != null) visual.localScale = new Vector3(x, y, 1);
    }

    void RecuperarEscala()
    {
        if (visual != null) visual.localScale = Vector3.Lerp(visual.localScale, Vector3.one, Time.deltaTime * 12f);
    }

    /// <summary>Impulso hacia arriba (lo usan las flores despiertas).</summary>
    public void Impulsar(float fuerza)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);
        saltando = false;
        ultimoSuelo = -10;
        Estirar(0.7f, 1.35f);
    }

    /// <summary>Regresa a Lumi a un punto (al caer en un charco) sin quitarle nada.</summary>
    public void Reaparecer(Vector3 punto)
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = punto;
        Efectos.Estallido(punto + Vector3.up * 0.6f, new Color(0.7f, 1f, 0.5f), new Color(1f, 1f, 0.7f), 25, 3f, 0.25f);
    }

    /// <summary>Celebración al terminar el nivel.</summary>
    public void Celebrar()
    {
        Bloqueado = true;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (animador != null) animador.Reproducir("feliz");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + Vector3.up * 0.02f, tamanoPies);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.6f, radioInteraccion);
    }
}
