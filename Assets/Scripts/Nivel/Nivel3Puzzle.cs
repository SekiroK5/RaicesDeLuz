using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Nivel 3 "El Corazón de la Ceiba" (puzzle). Dentro del tronco, las raíces que llevan la savia están revueltas.
/// El jugador acomoda cinco piezas con los pasos de la fotosíntesis en el camino de la raíz (A) a la flor (B):
/// las mueve, las intercambia y las gira. Al presionar "Enviar savia", la luz recorre el camino y se detiene en la
/// primera conexión incorrecta, que parpadea en rojo, y el Abuelo Ceiba da una pista de causa y efecto.
/// - No hay temporizador: el tiempo solo aparece como dato en la pantalla final.
/// - No hay Game Over: no se limita el número de intentos, porque el nivel evalúa el razonamiento y no la prisa.
///   Los intentos fallidos solo bajan el puntaje.
/// </summary>
public class Nivel3Puzzle : MonoBehaviour
{
    public ControladorNivel nivel;
    public DialogoCeiba dialogo;
    public RanuraRaiz[] camino;           // En orden, de A a B
    public RanuraRaiz[] bandeja;
    public PiezaRaiz[] piezas;
    public Button botonEnviar;
    public Text textoIntentos;
    public RectTransform puntoA, puntoB, flor;
    public Image brilloFlor;
    public Image[] uniones;               // Tramos fijos entre A, las casillas y B (se iluminan con la savia)

    static readonly string[] PistaPaso =
    {
        "",
        "Todo empieza abajo, en el suelo: primero la raíz absorbe el agua y los minerales.",
        "Una vez que la raíz tiene el agua, esta debe SUBIR por el tallo hasta llegar a las hojas.",
        "Con el agua ya en la hoja, la hoja necesita lo demás: toma CO2 del aire y capta la luz del sol.",
        "Cuando la hoja ya tiene agua, CO2 y luz, puede fabricar su alimento: produce glucosa y libera oxígeno.",
        "Al final, la glucosa que se produjo viaja por toda la planta y le da energía para crecer y florecer.",
    };

    public bool PuedeEditar { get; private set; } = true;
    PiezaRaiz seleccionada;
    int intentos, fallos;
    Color colorUnion = new Color(0.45f, 0.3f, 0.2f);

    void Start()
    {
        // Las piezas empiezan revueltas en la bandeja y giradas al azar
        var orden = new System.Collections.Generic.List<PiezaRaiz>(piezas);
        for (int i = 0; i < orden.Count; i++)
        {
            int j = Random.Range(i, orden.Count);
            (orden[i], orden[j]) = (orden[j], orden[i]);
        }
        for (int i = 0; i < orden.Count; i++)
        {
            orden[i].rotacion = Random.Range(0, 4);
            orden[i].AplicarRotacion();
            orden[i].Poner(bandeja[i]);
        }
        foreach (var u in uniones) u.color = colorUnion;
        botonEnviar.onClick.AddListener(Enviar);
        ActualizarTexto();
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        yield return new WaitForSeconds(0.8f);
        dialogo.Decir("Lumi, estás dentro de mi tronco. Mis raíces están revueltas y la savia de luz no llega a mi flor. Acomoda los pasos de la fotosíntesis en orden, de la raíz (A) a la flor (B). Tómate tu tiempo.", 9f);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.rKey.wasPressedThisFrame && seleccionada != null && PuedeEditar && nivel.Jugando) seleccionada.Girar();
    }

    public void Seleccionar(PiezaRaiz p)
    {
        if (seleccionada != null) seleccionada.transform.localScale = Vector3.one;
        seleccionada = p;
    }

    /// <summary>Pone la pieza en la casilla; si ya había otra, se intercambian.</summary>
    public void Colocar(PiezaRaiz p, RanuraRaiz destino)
    {
        var origen = p.Ranura;
        if (destino == null || destino == origen) { p.Poner(origen); return; }
        var otra = destino.pieza;
        origen.pieza = null;
        p.Poner(destino);
        if (otra != null) otra.Poner(origen);
        AudioJuego.Reproducir(Sfx.Clic);
        AlCambiar();
    }

    public void AlCambiar()
    {
        foreach (var r in camino) r.Pintar(r.colorNormal);
        foreach (var pz in piezas) pz.Energizar(false);
        foreach (var u in uniones) u.color = colorUnion;
    }

    void Enviar()
    {
        if (!PuedeEditar || !nivel.Jugando) return;
        AudioJuego.Reproducir(Sfx.Clic);
        StartCoroutine(Fluir());
    }

    IEnumerator Fluir()
    {
        PuedeEditar = false;
        botonEnviar.interactable = false;
        intentos++;
        AlCambiar();
        Iluminar(0);
        yield return new WaitForSeconds(0.35f);

        for (int i = 0; i < camino.Length; i++)
        {
            var r = camino[i];
            string pista = Revisar(r, out bool bien);
            if (!bien)
            {
                fallos++;
                AudioJuego.Reproducir(Sfx.Error);
                dialogo.Decir(pista, 8f);
                for (int b = 0; b < 4; b++)
                {
                    r.Pintar(new Color(1f, 0.3f, 0.3f));
                    yield return new WaitForSeconds(0.18f);
                    r.Pintar(r.colorNormal);
                    yield return new WaitForSeconds(0.12f);
                }
                r.Pintar(new Color(1f, 0.45f, 0.4f));
                ActualizarTexto();
                PuedeEditar = true;
                botonEnviar.interactable = true;
                yield break;
            }
            r.Pintar(new Color(0.6f, 1f, 0.45f));
            r.pieza.Energizar(true);
            AudioJuego.Reproducir(Sfx.Flujo, 1f + i * 0.12f);
            Efectos.Estallido(AMundo((RectTransform)r.transform), new Color(0.7f, 1f, 0.5f), new Color(1f, 0.95f, 0.5f), 12, 2f, 0.2f);
            Iluminar(i + 1);
            yield return new WaitForSeconds(0.45f);
        }
        StartCoroutine(Victoria());
    }

    void Iluminar(int union)
    {
        if (union < uniones.Length) uniones[union].color = new Color(0.75f, 1f, 0.45f);
    }

    /// <summary>Valida la casilla: pieza puesta, paso correcto (causa y efecto) y conexión bien girada.</summary>
    string Revisar(RanuraRaiz r, out bool bien)
    {
        bien = false;
        var p = r.pieza;
        int esperado = r.pasoEsperado;
        if (p == null)
            return $"La savia se detuvo: falta una raíz en el tramo {esperado}. Arrastra una pieza de la bandeja.";
        if (p.paso == 0)
            return $"«{p.Texto}»: {p.explicacion} Esa pieza no va en el camino.";
        if (p.paso > esperado)
            return $"Todavía no: «{p.Texto}» pasa DESPUÉS. Piensa qué causa eso. {PistaPaso[esperado]}";
        if (p.paso < esperado)
            return $"«{p.Texto}» tiene que pasar ANTES, más cerca de la raíz. {PistaPaso[esperado]}";
        if (!p.Conecta(r.entrada, r.salida))
            return "¡Ese paso es el correcto! Pero el tramo está girado y la savia no puede pasar. Gíralo con clic derecho o con la tecla R.";
        bien = true;
        return "";
    }

    IEnumerator Victoria()
    {
        AudioJuego.Reproducir(Sfx.Flor);
        var pos = AMundo(flor);
        for (int i = 0; i < 4; i++)
        {
            Efectos.Estallido(pos, new Color(1f, 0.85f, 0.4f), new Color(1f, 0.55f, 0.8f), 35, 5f, 0.35f);
            yield return new WaitForSeconds(0.15f);
        }
        for (float t = 0; t < 1; t += Time.deltaTime * 1.5f)
        {
            flor.localScale = Vector3.one * (1 + Mathf.Sin(t * Mathf.PI) * 0.4f + t * 0.2f);
            if (brilloFlor != null) brilloFlor.color = new Color(1, 1, 0.7f, t * 0.8f);
            yield return null;
        }
        if (nivel.lumi != null) nivel.lumi.Celebrar();
        dialogo.Decir("¡La savia de luz llegó a mi flor! El agua subió, la hoja captó la luz, se hizo el alimento… y ahora todo el bosque despierta. ¡Gracias, Lumi!", 0);
        yield return new WaitForSeconds(3.5f);
        int bono = Mathf.Max(300, 1000 - fallos * 100);
        nivel.TerminarNivel(bono, $"Ordenaste la fotosíntesis en {intentos} intento(s). Cada paso causa el siguiente: agua → transporte → luz y CO2 → glucosa → crecimiento.");
    }

    Vector3 AMundo(RectTransform rt)
    {
        var cam = Camera.main;
        Vector3 p = cam.ScreenToWorldPoint(RectTransformUtility.WorldToScreenPoint(null, rt.position));
        p.z = 0;
        return p;
    }

    void ActualizarTexto()
    {
        textoIntentos.text = $"Intentos: {intentos}";
    }
}
