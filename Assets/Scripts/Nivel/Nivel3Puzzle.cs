using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Nivel 3 "El Corazón de la Ceiba" (puzzle). Dentro del tronco hay TRES raíces revueltas, cada una con una función:
///   1. Raíz del agua: cómo entra y sube el agua.     2. Raíz de la luz: cómo la hoja fabrica la glucosa.
///   3. Raíz de la vida: cómo se reparte la energía para crecer y florecer.
/// En cada raíz el jugador acomoda las piezas (pasos del proceso) en el camino de A a B: las mueve, las intercambia y
/// las gira. Al presionar "Enviar savia", la luz recorre el camino y se detiene en la primera conexión incorrecta,
/// que parpadea en rojo, con una pista de causa y efecto. Al resolver cada raíz, el Abuelo Ceiba explica esa parte.
/// - No hay temporizador: el tiempo solo aparece como dato en la pantalla final.
/// - No hay Game Over: no se limitan los intentos, porque el nivel evalúa el razonamiento y no la prisa. Solo los
///   errores de razonamiento (orden o distractor) bajan el puntaje; girar mal una pieza no.
/// </summary>
public class Nivel3Puzzle : MonoBehaviour
{
    [System.Serializable]
    public class Raiz
    {
        public string nombre;
        [TextArea] public string explicacion;
        public string[] pistas;              // pistas[i] = qué causa el paso i (empieza en 1)
        public GameObject raiz;
        public RanuraRaiz[] camino;
        public RanuraRaiz[] bandeja;
        public PiezaRaiz[] piezas;
        public Image[] uniones;
        public RectTransform flor;
    }

    public ControladorNivel nivel;
    public DialogoCeiba dialogo;
    public Raiz[] raices;
    public Button botonEnviar;
    public Text textoIntentos, textoRaiz;
    public PantallaModal pantallaComoJugar, pantallaExplicacion;
    public RectTransform florCorazon;
    public GameObject[] ocultarAlFinal;
    public Image brilloCorazon;

    public bool PuedeEditar { get; private set; }
    Raiz actual;
    PiezaRaiz seleccionada;
    int intentos, fallos;
    bool soloGiro, resuelta;
    readonly Color colorUnion = new Color(0.45f, 0.3f, 0.2f);

    void Start()
    {
        botonEnviar.onClick.AddListener(Enviar);
        foreach (var r in raices) r.raiz.SetActive(false);
        florCorazon.gameObject.SetActive(false);
        ActualizarTexto();
        StartCoroutine(Partida());
    }

    IEnumerator Partida()
    {
        yield return pantallaComoJugar.Mostrar("Cómo se juega", "", "¡A jugar!");
        for (int i = 0; i < raices.Length; i++)
        {
            actual = raices[i];
            Preparar(actual);
            textoRaiz.text = $"Raíz {i + 1} de {raices.Length} · {actual.nombre}";
            dialogo.Decir("Acomoda los pasos en orden, de la raíz (A) a la flor (B).", 4f);
            resuelta = false;
            PuedeEditar = true;
            botonEnviar.interactable = true;
            while (!resuelta) yield return null;
            PuedeEditar = false;
            yield return new WaitForSeconds(1.2f);
            string boton = i + 1 < raices.Length ? "¡A la siguiente raíz!" : "Despertar al Abuelo";
            yield return pantallaExplicacion.Mostrar($"¡{actual.nombre} lista!", actual.explicacion, boton);
            actual.raiz.SetActive(false);
        }
        yield return Victoria();
    }

    void Preparar(Raiz r)
    {
        r.raiz.SetActive(true);
        // Las piezas empiezan revueltas en la bandeja y giradas al azar
        var orden = new System.Collections.Generic.List<PiezaRaiz>(r.piezas);
        for (int i = 0; i < orden.Count; i++)
        {
            int j = Random.Range(i, orden.Count);
            (orden[i], orden[j]) = (orden[j], orden[i]);
        }
        foreach (var s in r.camino) s.pieza = null;
        foreach (var s in r.bandeja) s.pieza = null;
        for (int i = 0; i < orden.Count; i++)
        {
            orden[i].rotacion = Random.Range(0, 4);
            orden[i].AplicarRotacion();
            orden[i].Poner(r.bandeja[i]);
        }
        AlCambiar();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.rKey.wasPressedThisFrame && seleccionada != null && PuedeEditar && nivel.Jugando) seleccionada.Girar();
    }

    public void Seleccionar(PiezaRaiz p) => seleccionada = p;

    /// <summary>Pone la pieza en la casilla; si ya había otra, se intercambian.</summary>
    public void Colocar(PiezaRaiz p, RanuraRaiz destino)
    {
        var origen = p.Ranura;
        if (destino == null || destino == origen || !destino.gameObject.activeInHierarchy) { p.Poner(origen); return; }
        var otra = destino.pieza;
        origen.pieza = null;
        p.Poner(destino);
        if (otra != null) otra.Poner(origen);
        AudioJuego.Reproducir(Sfx.Clic);
        AlCambiar();
    }

    public void AlCambiar()
    {
        if (actual == null) return;
        foreach (var r in actual.camino) r.Pintar(r.colorNormal);
        foreach (var pz in actual.piezas) pz.Energizar(false);
        foreach (var u in actual.uniones) u.color = colorUnion;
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
        ActualizarTexto();
        AlCambiar();
        Iluminar(0);
        yield return new WaitForSeconds(0.35f);

        for (int i = 0; i < actual.camino.Length; i++)
        {
            var r = actual.camino[i];
            string pista = Revisar(r, out bool bien);
            if (!bien)
            {
                if (!soloGiro) fallos++;   // Girar mal es un detalle de manejo: no baja el puntaje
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
        // La savia llegó a la flor de esta raíz
        AudioJuego.Reproducir(Sfx.Flor);
        Efectos.Estallido(AMundo(actual.flor), new Color(1f, 0.85f, 0.4f), new Color(1f, 0.55f, 0.8f), 35, 5f, 0.3f);
        for (float t = 0; t < 1; t += Time.deltaTime * 2.5f)
        {
            actual.flor.localScale = Vector3.one * (1 + Mathf.Sin(t * Mathf.PI) * 0.35f);
            yield return null;
        }
        actual.flor.localScale = Vector3.one;
        resuelta = true;
    }

    void Iluminar(int union)
    {
        if (union < actual.uniones.Length) actual.uniones[union].color = new Color(0.75f, 1f, 0.45f);
    }

    /// <summary>Valida la casilla: pieza puesta, paso correcto (causa y efecto) y conexión bien girada.</summary>
    string Revisar(RanuraRaiz r, out bool bien)
    {
        bien = false;
        soloGiro = false;
        var p = r.pieza;
        int esperado = r.pasoEsperado;
        string pista = esperado < actual.pistas.Length ? actual.pistas[esperado] : "";
        if (p == null)
            return $"La savia se detuvo: falta una pieza en el tramo {esperado}. Arrastra una de la bandeja.";
        if (p.paso == 0)
            return $"«{p.Texto}»: {p.explicacion} Esa pieza no va en el camino.";
        if (p.paso > esperado)
            return $"Todavía no: «{p.Texto}» pasa DESPUÉS. {pista}";
        if (p.paso < esperado)
            return $"«{p.Texto}» tiene que pasar ANTES, más cerca de la raíz (A). {pista}";
        soloGiro = true;
        if (!p.Conecta(r.entrada, r.salida))
            return "¡Ese paso es el correcto! Pero la pieza está girada y la savia no pasa. Gírala con clic derecho o con R.";
        bien = true;
        return "";
    }

    IEnumerator Victoria()
    {
        // Las tres raíces funcionan: se abre la flor del corazón
        foreach (var g in ocultarAlFinal) if (g != null) g.SetActive(false);
        textoRaiz.text = "¡Las 3 raíces despertaron!";
        florCorazon.gameObject.SetActive(true);
        AudioJuego.Reproducir(Sfx.Victoria);
        var pos = AMundo(florCorazon);
        for (int i = 0; i < 4; i++)
        {
            Efectos.Estallido(pos, new Color(1f, 0.85f, 0.4f), new Color(1f, 0.55f, 0.8f), 40, 5f, 0.35f);
            yield return new WaitForSeconds(0.15f);
        }
        for (float t = 0; t < 1; t += Time.deltaTime)
        {
            florCorazon.localScale = Vector3.one * Mathf.SmoothStep(0.2f, 1f, t);
            if (brilloCorazon != null) brilloCorazon.color = new Color(1, 1, 0.7f, t * 0.8f);
            yield return null;
        }
        dialogo.Decir("¡Mis tres raíces despertaron! El agua sube, la hoja fabrica la glucosa y la energía llega a todo el bosque. ¡Gracias, Lumi!", 0);
        yield return new WaitForSeconds(3.5f);
        int bono = Mathf.Max(300, 1500 - fallos * 100);
        nivel.TerminarNivel(bono, $"Despertaste las 3 raíces en {intentos} intento(s). Agua que sube → luz que fabrica glucosa → energía para crecer y florecer.");
    }

    Vector3 AMundo(RectTransform rt)
    {
        var cam = Camera.main;
        Vector3 p = cam.ScreenToWorldPoint(RectTransformUtility.WorldToScreenPoint(null, rt.position));
        p.z = 0;
        return p;
    }

    void ActualizarTexto() => textoIntentos.text = $"Intentos: {intentos}";
}
