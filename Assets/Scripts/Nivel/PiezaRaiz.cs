using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Pieza del puzzle: un tramo de raíz con un paso de la fotosíntesis escrito. Se arrastra con el mouse para
/// moverla o intercambiarla con otra, y se gira con clic derecho (o con R sobre la pieza seleccionada).
/// El tramo es recto o en curva; solo el conducto gira, el texto siempre queda derecho para poder leerlo.
/// </summary>
public class PiezaRaiz : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public int paso;               // 1..5 en orden; 0 = distractor (no es parte de la fotosíntesis)
    public string explicacion;     // Para los distractores: por qué no va
    public bool curva;
    public int rotacion;           // Giros de 90° en sentido del reloj
    public RectTransform conducto;
    public Image imagenConducto;
    public Text texto;
    public Nivel3Puzzle puzzle;

    public RanuraRaiz Ranura { get; set; }
    public string Texto => texto.text;

    static readonly Color ColorConducto = new Color(0.62f, 0.42f, 0.25f);
    RectTransform rt;
    CanvasGroup grupo;
    Canvas canvas;
    Transform padreAnterior;

    void Awake()
    {
        rt = (RectTransform)transform;
        grupo = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();
        Energizar(false);
        AplicarRotacion();
    }

    /// <summary>¿El tramo conecta estos dos lados? (0 arriba, 1 derecha, 2 abajo, 3 izquierda)</summary>
    public bool Conecta(int a, int b)
    {
        // Sin girar: recta = arriba-abajo; curva = arriba-derecha
        int l1 = (0 + rotacion) % 4;
        int l2 = ((curva ? 1 : 2) + rotacion) % 4;
        return (l1 == a && l2 == b) || (l1 == b && l2 == a);
    }

    public void Girar()
    {
        rotacion = (rotacion + 1) % 4;
        AplicarRotacion();
        AudioJuego.Reproducir(Sfx.Clic, 1.2f);
        puzzle.AlCambiar();
    }

    public void AplicarRotacion() => conducto.localRotation = Quaternion.Euler(0, 0, -90 * rotacion);

    public void Energizar(bool si) => imagenConducto.color = si ? new Color(0.75f, 1f, 0.45f) : ColorConducto;

    public void OnPointerClick(PointerEventData e)
    {
        if (!puzzle.PuedeEditar) return;
        puzzle.Seleccionar(this);
        if (e.button == PointerEventData.InputButton.Right) Girar();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!puzzle.PuedeEditar || e.button != PointerEventData.InputButton.Left) return;
        puzzle.Seleccionar(this);
        padreAnterior = transform.parent;
        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
        grupo.blocksRaycasts = false;
        transform.localScale = Vector3.one * 1.08f;
    }

    public void OnDrag(PointerEventData e)
    {
        if (grupo.blocksRaycasts) return;
        rt.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (grupo.blocksRaycasts) return;
        grupo.blocksRaycasts = true;
        transform.localScale = Vector3.one;
        RanuraRaiz destino = null;
        if (e.pointerCurrentRaycast.gameObject != null)
        {
            destino = e.pointerCurrentRaycast.gameObject.GetComponentInParent<RanuraRaiz>();
            var otra = e.pointerCurrentRaycast.gameObject.GetComponentInParent<PiezaRaiz>();
            if (destino == null && otra != null) destino = otra.Ranura;
        }
        transform.SetParent(padreAnterior, true);
        puzzle.Colocar(this, destino != null ? destino : Ranura);
    }

    /// <summary>Acomoda la pieza en una casilla.</summary>
    public void Poner(RanuraRaiz r)
    {
        Ranura = r;
        r.pieza = this;
        transform.SetParent(r.transform, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }
}
