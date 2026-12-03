using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lumi apunta con el mouse y lanza semillas de luz con clic izquierdo. La munición es limitada y, durante la
/// "recarga" (después de un error), no se puede lanzar.
/// </summary>
public class LanzadorSemillas : MonoBehaviour
{
    public Proyectil prefabSemilla;
    public Transform mira;
    public ControlLumi lumi;
    public float cadencia = 0.28f;
    public Vector3 salida = new Vector3(0, 0.75f, 0);

    public int Municion { get; set; }
    public bool Recargando { get; set; }

    float ultimo = -10;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        Cursor.visible = false;
    }

    void OnDestroy() => Cursor.visible = true;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || cam == null) return;
        bool pausado = Time.timeScale == 0;
        // Sobre la interfaz (botones, pantallas de instrucciones) se ve el cursor normal; en el juego, la mira
        bool sobreInterfaz = UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
        Cursor.visible = pausado || sobreInterfaz || !(ControladorNivel.Actual?.Jugando ?? true);
        var pos = cam.ScreenToWorldPoint(mouse.position.ReadValue());
        pos.z = 0;
        if (mira != null)
        {
            mira.position = pos;
            mira.gameObject.SetActive(!Cursor.visible);
            mira.localScale = Vector3.one * (Recargando ? 0.75f : 1f);
        }
        if (pausado || ControladorNivel.Actual == null || !ControladorNivel.Actual.Jugando) return;
        if (mouse.leftButton.wasPressedThisFrame && !sobreInterfaz && Time.time - ultimo >= cadencia)
        {
            if (Recargando || Municion <= 0)
            {
                AudioJuego.Reproducir(Sfx.Error, 1.4f);
                return;
            }
            ultimo = Time.time;
            Municion--;
            var origen = transform.position + salida;
            var s = Instantiate(prefabSemilla, origen, Quaternion.identity);
            s.gameObject.SetActive(true);
            s.Lanzar(pos - origen);
            AudioJuego.Reproducir(Sfx.Disparo, Random.Range(0.95f, 1.1f));
            if (lumi != null && lumi.animador != null)
            {
                lumi.animador.render.flipX = pos.x < transform.position.x;
                lumi.animador.Reproducir("lanzar", true);
                lumi.Lanzando = 0.3f;
            }
        }
    }
}
