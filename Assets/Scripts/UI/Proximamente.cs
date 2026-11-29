using UnityEngine;
using UnityEngine.UI;

/// <summary>Aviso para los niveles que todavía están en desarrollo (se reemplaza en los siguientes avances).</summary>
public class Proximamente : MonoBehaviour
{
    public Button volver;

    void Awake() => volver.onClick.AddListener(() => { AudioJuego.Reproducir(Sfx.Clic); Escenas.Cargar(Escenas.Menu); });
    void Start() => AudioJuego.Musica(Tema.Menu);
}
