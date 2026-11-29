using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Al soltar el deslizador de efectos suena un ejemplo con el volumen elegido.</summary>
public class DeslizadorConSonido : MonoBehaviour, IPointerUpHandler
{
    public void OnPointerUp(PointerEventData e) => AudioJuego.Reproducir(Sfx.Rocio);
}
