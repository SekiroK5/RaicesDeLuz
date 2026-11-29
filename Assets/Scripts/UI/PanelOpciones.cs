using UnityEngine;
using UnityEngine.UI;

/// <summary>Opciones: volumen de música y de efectos. Se guardan al moverlos.</summary>
public class PanelOpciones : MonoBehaviour
{
    public Slider musica;
    public Slider efectos;
    public Text valorMusica, valorEfectos;
    public Button cerrar;

    void Awake()
    {
        musica.onValueChanged.AddListener(v => { Guardado.VolumenMusica = v; AudioJuego.ActualizarVolumen(); Mostrar(); });
        efectos.onValueChanged.AddListener(v => { Guardado.VolumenEfectos = v; AudioJuego.ActualizarVolumen(); Mostrar(); });
        cerrar.onClick.AddListener(Cerrar);
    }

    public void Abrir()
    {
        musica.SetValueWithoutNotify(Guardado.VolumenMusica);
        efectos.SetValueWithoutNotify(Guardado.VolumenEfectos);
        Mostrar();
        gameObject.SetActive(true);
    }

    public void Cerrar()
    {
        AudioJuego.Reproducir(Sfx.Clic);
        gameObject.SetActive(false);
    }

    void Mostrar()
    {
        valorMusica.text = Mathf.RoundToInt(musica.value * 100) + "%";
        valorEfectos.text = Mathf.RoundToInt(efectos.value * 100) + "%";
    }
}
