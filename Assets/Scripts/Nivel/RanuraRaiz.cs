using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Casilla del puzzle. Las del camino esperan un paso de la fotosíntesis y por dónde entra y sale la savia
/// (0 = arriba, 1 = derecha, 2 = abajo, 3 = izquierda). Las de la bandeja solo guardan piezas.
/// </summary>
public class RanuraRaiz : MonoBehaviour
{
    public bool enCamino;
    public int pasoEsperado;
    public int entrada, salida;
    public Image marco;
    public PiezaRaiz pieza;

    public Color colorNormal = new Color(0.55f, 0.45f, 0.35f, 0.9f);

    void Awake()
    {
        if (marco != null) marco.color = colorNormal;
    }

    public void Pintar(Color c)
    {
        if (marco != null) marco.color = c;
    }
}
