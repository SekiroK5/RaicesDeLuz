using System.Collections.Generic;
using UnityEngine;

public enum Sfx { Salto, Rocio, Flor, Brote, Trampolin, Caida, Victoria, Clic, Error, Dialogo, Disparo, Acierto, Flujo }
public enum Tema { Ninguno, Menu, Bosque, Plaga, Corazon }

/// <summary>
/// Reproduce la música y los efectos con el volumen de Opciones. Se crea solo la primera vez que se usa y
/// sobrevive a los cambios de escena, para que la música no se corte.
/// </summary>
public class AudioJuego : MonoBehaviour
{
    static AudioJuego instancia;
    AudioSource musica, efectos;
    readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();
    readonly Dictionary<Tema, AudioClip> temas = new Dictionary<Tema, AudioClip>();
    Tema temaActual = Tema.Ninguno;

    static AudioJuego Instancia
    {
        get
        {
            if (instancia == null)
            {
                var go = new GameObject("AudioJuego");
                DontDestroyOnLoad(go);
                instancia = go.AddComponent<AudioJuego>();
                instancia.musica = go.AddComponent<AudioSource>();
                instancia.musica.loop = true;
                instancia.musica.playOnAwake = false;
                instancia.efectos = go.AddComponent<AudioSource>();
                instancia.efectos.playOnAwake = false;
                instancia.AplicarVolumen();
            }
            return instancia;
        }
    }

    public static void Reproducir(Sfx sfx, float tono = 1f)
    {
        var a = Instancia;
        if (!a.clips.TryGetValue(sfx, out var clip))
        {
            clip = Crear(sfx);
            a.clips[sfx] = clip;
        }
        a.efectos.pitch = tono;
        a.efectos.PlayOneShot(clip);
    }

    public static void Musica(Tema tema)
    {
        var a = Instancia;
        if (a.temaActual == tema) return;
        a.temaActual = tema;
        if (tema == Tema.Ninguno) { a.musica.Stop(); return; }
        if (!a.temas.TryGetValue(tema, out var clip))
        {
            switch (tema)
            {
                case Tema.Menu: clip = Sintetizador.MusicaMenu(); break;
                case Tema.Plaga: clip = Sintetizador.MusicaPlaga(); break;
                case Tema.Corazon: clip = Sintetizador.MusicaCorazon(); break;
                default: clip = Sintetizador.MusicaBosque(); break;
            }
            a.temas[tema] = clip;
        }
        a.musica.clip = clip;
        a.musica.Play();
    }

    /// <summary>Lee el volumen guardado. Se llama al mover los deslizadores de Opciones.</summary>
    public static void ActualizarVolumen() => Instancia.AplicarVolumen();

    void AplicarVolumen()
    {
        musica.volume = Guardado.VolumenMusica * 0.6f;
        efectos.volume = Guardado.VolumenEfectos;
    }

    static AudioClip Crear(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.Salto: return Sintetizador.Salto();
            case Sfx.Rocio: return Sintetizador.Rocio();
            case Sfx.Flor: return Sintetizador.Flor();
            case Sfx.Brote: return Sintetizador.Brote();
            case Sfx.Trampolin: return Sintetizador.Trampolin();
            case Sfx.Caida: return Sintetizador.Caida();
            case Sfx.Victoria: return Sintetizador.Victoria();
            case Sfx.Error: return Sintetizador.Error();
            case Sfx.Dialogo: return Sintetizador.Dialogo();
            case Sfx.Disparo: return Sintetizador.Disparo();
            case Sfx.Acierto: return Sintetizador.Acierto();
            case Sfx.Flujo: return Sintetizador.Flujo();
            default: return Sintetizador.Clic();
        }
    }
}
