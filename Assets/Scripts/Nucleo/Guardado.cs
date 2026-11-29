using UnityEngine;

/// <summary>
/// Progreso del jugador con PlayerPrefs (en WebGL se guarda en el navegador): nivel desbloqueado, mejor puntaje de
/// cada nivel y volumen de música y efectos.
/// </summary>
public static class Guardado
{
    const string ClaveNivel = "nivel_desbloqueado";
    const string ClaveMusica = "volumen_musica";
    const string ClaveEfectos = "volumen_efectos";
    public const int TotalNiveles = 3;

    /// <summary>Hay partida guardada cuando el jugador ya empezó a jugar alguna vez.</summary>
    public static bool HayPartida => PlayerPrefs.HasKey(ClaveNivel);

    public static int NivelDesbloqueado => Mathf.Clamp(PlayerPrefs.GetInt(ClaveNivel, 1), 1, TotalNiveles);

    public static void IniciarPartida()
    {
        if (!HayPartida) { PlayerPrefs.SetInt(ClaveNivel, 1); PlayerPrefs.Save(); }
    }

    public static void Desbloquear(int nivel)
    {
        nivel = Mathf.Clamp(nivel, 1, TotalNiveles);
        if (!HayPartida || nivel > NivelDesbloqueado)
        {
            PlayerPrefs.SetInt(ClaveNivel, nivel);
            PlayerPrefs.Save();
        }
    }

    public static int MejorPuntaje(int nivel) => PlayerPrefs.GetInt("mejor_puntaje_" + nivel, 0);

    /// <summary>Guarda el puntaje si supera al mejor. Devuelve true si es nuevo récord.</summary>
    public static bool RegistrarPuntaje(int nivel, int puntaje)
    {
        if (puntaje <= MejorPuntaje(nivel)) return false;
        PlayerPrefs.SetInt("mejor_puntaje_" + nivel, puntaje);
        PlayerPrefs.Save();
        return true;
    }

    public static float VolumenMusica
    {
        get => PlayerPrefs.GetFloat(ClaveMusica, 0.6f);
        set { PlayerPrefs.SetFloat(ClaveMusica, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }

    public static float VolumenEfectos
    {
        get => PlayerPrefs.GetFloat(ClaveEfectos, 0.8f);
        set { PlayerPrefs.SetFloat(ClaveEfectos, Mathf.Clamp01(value)); PlayerPrefs.Save(); }
    }
}
