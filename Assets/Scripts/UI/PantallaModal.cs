using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Pantalla que detiene el nivel hasta que el jugador presiona el botón (o Espacio / Enter): "Cómo se juega",
/// el aviso de cada oleada y las explicaciones del Abuelo Ceiba. Puede mostrar hasta tres figuras con su nombre.
/// </summary>
public class PantallaModal : MonoBehaviour
{
    public GameObject raiz;
    public Text titulo, texto, textoBoton;
    public Button boton;
    public Image[] iconos;
    public Text[] nombres;

    bool cerrada;

    void Awake()
    {
        boton.onClick.AddListener(() => cerrada = true);
        raiz.SetActive(false);
    }

    /// <summary>Configura las figuras (sprite, color y nombre). Las que sobren se ocultan.</summary>
    public void Figuras(Sprite[] sprites, Color color, string[] textos)
    {
        if (iconos == null) return;
        for (int i = 0; i < iconos.Length; i++)
        {
            bool hay = sprites != null && i < sprites.Length;
            iconos[i].gameObject.SetActive(hay);
            if (nombres != null && i < nombres.Length) nombres[i].gameObject.SetActive(hay);
            if (!hay) continue;
            iconos[i].sprite = sprites[i];
            iconos[i].color = color;
            if (nombres != null && i < nombres.Length) nombres[i].text = textos[i];
        }
    }

    public IEnumerator Mostrar(string tituloTexto, string cuerpo, string botonTexto)
    {
        if (titulo != null) titulo.text = tituloTexto;
        if (texto != null) texto.text = cuerpo;
        if (textoBoton != null) textoBoton.text = botonTexto;
        raiz.SetActive(true);
        cerrada = false;
        yield return new WaitForSecondsRealtime(0.4f);   // Que no se cierre por accidente con un clic o salto anterior
        while (!cerrada)
        {
            var k = Keyboard.current;
            if (Time.timeScale > 0 && k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)) cerrada = true;
            yield return null;
        }
        AudioJuego.Reproducir(Sfx.Clic);
        raiz.SetActive(false);
    }
}
