using UnityEngine;

/// <summary>
/// Genera los efectos de sonido y la música del juego por código (síntesis de ondas), sin archivos de audio externos.
/// Todo el sonido es original del proyecto.
/// </summary>
public static class Sintetizador
{
    public const int Frecuencia = 22050;

    // ---------- utilidades ----------

    static float Nota(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

    static float Onda(string tipo, float fase)
    {
        float f = fase - Mathf.Floor(fase);
        switch (tipo)
        {
            case "tri": return 4f * Mathf.Abs(f - 0.5f) - 1f;
            case "cuad": return f < 0.5f ? 0.6f : -0.6f;
            default: return Mathf.Sin(2 * Mathf.PI * f);
        }
    }

    /// <summary>Agrega una nota con envolvente de ataque y caída exponencial.</summary>
    static void Tocar(float[] buf, float inicio, float dur, float hz, float vol, string tipo = "sin",
                      float ataque = 0.005f, float caida = 6f, float hzFinal = -1)
    {
        int i0 = Mathf.Max(0, (int)(inicio * Frecuencia));
        int n = (int)(dur * Frecuencia);
        float fase = 0;
        for (int k = 0; k < n && i0 + k < buf.Length; k++)
        {
            float t = k / (float)Frecuencia;
            float hzActual = hzFinal > 0 ? Mathf.Lerp(hz, hzFinal, t / dur) : hz;
            fase += hzActual / Frecuencia;
            float env = (t < ataque ? t / ataque : Mathf.Exp(-(t - ataque) * caida)) * Mathf.Clamp01((dur - t) / 0.02f);
            buf[i0 + k] += Onda(tipo, fase) * vol * env;
        }
    }

    static AudioClip Clip(string nombre, float[] buf, bool normalizar = true)
    {
        if (normalizar)
        {
            float max = 0.0001f;
            foreach (var v in buf) max = Mathf.Max(max, Mathf.Abs(v));
            float g = 0.9f / max;
            for (int i = 0; i < buf.Length; i++) buf[i] *= g;
        }
        var clip = AudioClip.Create(nombre, buf.Length, 1, Frecuencia, false);
        clip.SetData(buf, 0);
        return clip;
    }

    static float[] Buffer(float segundos) => new float[(int)(segundos * Frecuencia)];

    // ---------- efectos ----------

    public static AudioClip Salto()
    {
        var b = Buffer(0.22f);
        Tocar(b, 0, 0.2f, 330, 0.6f, "tri", 0.005f, 9f, 760);
        return Clip("salto", b);
    }

    public static AudioClip Rocio()
    {
        var b = Buffer(0.6f);
        Tocar(b, 0.00f, 0.5f, Nota(88), 0.5f, "sin", 0.002f, 7f);
        Tocar(b, 0.07f, 0.5f, Nota(95), 0.45f, "sin", 0.002f, 6f);
        Tocar(b, 0.07f, 0.4f, Nota(107), 0.12f, "sin", 0.002f, 10f);
        return Clip("rocio", b);
    }

    public static AudioClip Flor()
    {
        var b = Buffer(1.2f);
        int[] notas = { 72, 76, 79, 84, 88 };
        for (int i = 0; i < notas.Length; i++)
            Tocar(b, i * 0.08f, 0.8f, Nota(notas[i]), 0.4f, "tri", 0.004f, 4f);
        return Clip("flor", b);
    }

    public static AudioClip Brote()
    {
        var b = Buffer(0.9f);
        foreach (int n in new[] { 67, 71, 74 }) Tocar(b, 0, 0.85f, Nota(n), 0.3f, "sin", 0.02f, 3.5f);
        Tocar(b, 0.1f, 0.6f, Nota(86), 0.2f, "sin", 0.002f, 6f);
        return Clip("brote", b);
    }

    public static AudioClip Trampolin()
    {
        var b = Buffer(0.35f);
        Tocar(b, 0, 0.33f, 220, 0.6f, "sin", 0.003f, 6f, 880);
        Tocar(b, 0, 0.2f, 440, 0.2f, "tri", 0.003f, 10f, 1320);
        return Clip("trampolin", b);
    }

    public static AudioClip Caida()
    {
        var b = Buffer(0.5f);
        Tocar(b, 0, 0.45f, 700, 0.5f, "tri", 0.005f, 3f, 180);
        return Clip("caida", b);
    }

    public static AudioClip Victoria()
    {
        var b = Buffer(2.6f);
        int[] mel = { 72, 76, 79, 84, 79, 84, 88 };
        float[] t = { 0, 0.15f, 0.3f, 0.45f, 0.75f, 0.9f, 1.05f };
        for (int i = 0; i < mel.Length; i++) Tocar(b, t[i], 0.9f, Nota(mel[i]), 0.35f, "tri", 0.004f, 3f);
        foreach (int n in new[] { 60, 64, 67, 72 }) Tocar(b, 1.05f, 1.5f, Nota(n), 0.18f, "sin", 0.05f, 1.6f);
        return Clip("victoria", b);
    }

    public static AudioClip Clic()
    {
        var b = Buffer(0.08f);
        Tocar(b, 0, 0.07f, 1100, 0.5f, "sin", 0.001f, 40f, 900);
        return Clip("clic", b);
    }

    public static AudioClip Error()
    {
        var b = Buffer(0.4f);
        Tocar(b, 0, 0.18f, 220, 0.4f, "cuad", 0.003f, 8f, 180);
        Tocar(b, 0.18f, 0.2f, 165, 0.4f, "cuad", 0.003f, 8f, 140);
        return Clip("error", b);
    }

    public static AudioClip Dialogo()
    {
        var b = Buffer(0.06f);
        Tocar(b, 0, 0.05f, 520, 0.3f, "tri", 0.002f, 30f);
        return Clip("dialogo", b);
    }

    public static AudioClip Disparo()
    {
        var b = Buffer(0.25f);
        Tocar(b, 0, 0.22f, 900, 0.5f, "tri", 0.002f, 12f, 420);
        Tocar(b, 0, 0.12f, 1800, 0.15f, "sin", 0.002f, 20f, 900);
        return Clip("disparo", b);
    }

    public static AudioClip Acierto()
    {
        var b = Buffer(0.5f);
        Tocar(b, 0.00f, 0.35f, Nota(79), 0.45f, "tri", 0.002f, 7f);
        Tocar(b, 0.07f, 0.4f, Nota(86), 0.4f, "tri", 0.002f, 6f);
        Tocar(b, 0.07f, 0.3f, Nota(98), 0.12f, "sin", 0.002f, 9f);
        return Clip("acierto", b);
    }

    /// <summary>Pulso de la savia al pasar por cada tramo del puzzle (se sube el tono en cada tramo).</summary>
    public static AudioClip Flujo()
    {
        var b = Buffer(0.45f);
        Tocar(b, 0, 0.4f, Nota(72), 0.4f, "sin", 0.01f, 5f);
        Tocar(b, 0, 0.4f, Nota(79), 0.2f, "tri", 0.01f, 6f);
        return Clip("flujo", b);
    }

    // ---------- música ----------

    /// <summary>
    /// Música en bucle: acordes suaves (pad), bajo y un arpegio pentatónico. La semilla fija hace que siempre suene igual.
    /// </summary>
    public static AudioClip Musica(string nombre, int[][] acordes, float bpm, int semilla, float brilloArpegio)
    {
        float pulso = 60f / bpm;
        int compases = acordes.Length;
        float dur = compases * 4 * pulso;
        var b = Buffer(dur);
        var rnd = new System.Random(semilla);
        int[] penta = { 0, 2, 4, 7, 9 };

        for (int c = 0; c < compases; c++)
        {
            float t0 = c * 4 * pulso;
            var acorde = acordes[c];
            // Pad: notas del acorde con ataque lento y un leve desafinado
            foreach (int n in acorde)
            {
                Tocar(b, t0, 4 * pulso + 0.3f, Nota(n), 0.09f, "sin", 0.6f, 0.35f);
                Tocar(b, t0, 4 * pulso + 0.3f, Nota(n) * 1.004f, 0.06f, "tri", 0.8f, 0.4f);
            }
            // Bajo en el 1 y el 3
            Tocar(b, t0, 1.8f * pulso, Nota(acorde[0] - 12), 0.22f, "sin", 0.01f, 1.2f);
            Tocar(b, t0 + 2 * pulso, 1.8f * pulso, Nota(acorde[0] - 12), 0.16f, "sin", 0.01f, 1.4f);
            // Arpegio en corcheas
            for (int k = 0; k < 8; k++)
            {
                if (rnd.NextDouble() < 0.2) continue;
                int raiz = acorde[0] + 12;
                int nota = raiz + penta[rnd.Next(penta.Length)] + (rnd.NextDouble() < 0.3 ? 12 : 0);
                Tocar(b, t0 + k * pulso / 2, 0.6f, Nota(nota), 0.08f * brilloArpegio, "tri", 0.003f, 5f);
                Tocar(b, t0 + k * pulso / 2, 0.4f, Nota(nota + 12), 0.025f * brilloArpegio, "sin", 0.003f, 7f);
            }
        }
        float max = 0.0001f;
        foreach (var v in b) max = Mathf.Max(max, Mathf.Abs(v));
        for (int i = 0; i < b.Length; i++) b[i] *= 0.75f / max;
        return Clip(nombre, b, false);
    }

    public static AudioClip MusicaMenu() => Musica("musica_menu", new[]
    {
        new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 55, 59, 62 },
        new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 55, 59, 62 }, new[] { 55, 59, 62 },
    }, 76, 7, 0.7f);

    /// <summary>Nivel 2: más rápida y en menor, con más tensión.</summary>
    public static AudioClip MusicaPlaga() => Musica("musica_plaga", new[]
    {
        new[] { 50, 53, 57 }, new[] { 50, 53, 57 }, new[] { 46, 50, 53 }, new[] { 48, 52, 55 },
        new[] { 50, 53, 57 }, new[] { 55, 58, 62 }, new[] { 46, 50, 53 }, new[] { 52, 56, 59 },
    }, 118, 33, 1.2f);

    /// <summary>Nivel 3: lenta y tranquila, para pensar sin prisa.</summary>
    public static AudioClip MusicaCorazon() => Musica("musica_corazon", new[]
    {
        new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 50, 53, 57 }, new[] { 46, 50, 53 },
        new[] { 53, 57, 60 }, new[] { 48, 52, 55 }, new[] { 46, 50, 53 }, new[] { 48, 52, 55 },
    }, 68, 45, 0.6f);

    public static AudioClip MusicaBosque() => Musica("musica_bosque", new[]
    {
        new[] { 48, 52, 55 }, new[] { 57, 60, 64 }, new[] { 53, 57, 60 }, new[] { 55, 59, 62 },
        new[] { 48, 52, 55 }, new[] { 57, 60, 64 }, new[] { 50, 53, 57 }, new[] { 55, 59, 62 },
    }, 92, 21, 1f);
}
