using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Los botones crecen un poco al pasar el mouse o al seleccionarlos con el teclado.</summary>
public class BotonAnimado : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public float escalaEncima = 1.07f;
    bool encima;

    public void OnPointerEnter(PointerEventData e) { encima = true; AudioJuego.Reproducir(Sfx.Dialogo, 1.4f); }
    public void OnPointerExit(PointerEventData e) => encima = false;
    public void OnSelect(BaseEventData e) => encima = true;
    public void OnDeselect(BaseEventData e) => encima = false;

    void OnDisable()
    {
        encima = false;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        float objetivo = encima ? escalaEncima : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * objetivo, Time.unscaledDeltaTime * 14f);
    }
}
