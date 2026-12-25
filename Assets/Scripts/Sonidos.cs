using UnityEngine;

// Efectos de sonido y música generados por código (no hace falta ningún .wav).
// Va en el objeto "Efectos". Desde cualquier script: Sonidos.Moneda(), Sonidos.Caida()...
public class Sonidos : MonoBehaviour
{
    public static Sonidos I;

    [Range(0f, 1f)] public float volumenEfectos = 0.8f;
    [Range(0f, 1f)] public float volumenMusica = 0.16f;
    public bool conMusica = true;

    const int SR = 44100;
    AudioSource sfx, mus;
    AudioClip cMoneda, cTemblor, cBeep, cYa, cCaida, cPausa, cMusica, cHito;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;

        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.ignoreListenerPause = true;   // se oye aunque la música esté en pausa

        mus = gameObject.AddComponent<AudioSource>();
        mus.playOnAwake = false;
        mus.loop = true;
        mus.volume = volumenMusica;

        cMoneda  = GenMoneda();
        cTemblor = GenTemblor();
        cBeep    = GenTono("Beep", 660f, 0.15f, 0.5f);
        cYa      = GenTono("Ya", 1320f, 0.35f, 0.55f);
        cCaida   = GenCaida();
        cPausa   = GenTono("Pausa", 520f, 0.08f, 0.4f);
        cHito    = GenHito();
        cMusica  = GenMusica();
        mus.clip = cMusica;
    }

    // ---------- API ----------
    public static void Moneda()  { Tocar(I ? I.cMoneda : null, 0.9f, Random.Range(0.97f, 1.08f)); }
    public static void Temblor() { Tocar(I ? I.cTemblor : null, 0.18f, Random.Range(0.85f, 1.15f)); }
    public static void Beep()    { Tocar(I ? I.cBeep : null, 0.7f, 1f); }
    public static void Ya()      { Tocar(I ? I.cYa : null, 0.8f, 1f); }
    public static void Caida()   { Tocar(I ? I.cCaida : null, 0.9f, 1f); }
    public static void Pausa()   { Tocar(I ? I.cPausa : null, 0.6f, 1f); }
    public static void Hito()    { Tocar(I ? I.cHito : null, 0.8f, 1f); }

    public static void EmpezarMusica() { if (I && I.conMusica && !I.mus.isPlaying) I.mus.Play(); }
    public static void PararMusica()   { if (I) I.mus.Stop(); }
    public static void PausarMusica(bool p) { if (I) { if (p) I.mus.Pause(); else I.mus.UnPause(); } }

    static void Tocar(AudioClip c, float vol, float pitch)
    {
        if (I == null || c == null) return;
        I.sfx.pitch = pitch;
        I.sfx.PlayOneShot(c, vol * I.volumenEfectos);
    }

    // ---------- Síntesis ----------
    static float Seno(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);

    static AudioClip Crear(string nombre, float[] d)
    {
        AudioClip c = AudioClip.Create(nombre, d.Length, 1, SR, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip GenMoneda()
    {
        int n = (int)(SR * 0.35f);
        float[] d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SR;
            float f = t < 0.075f ? 987.8f : 1318.5f;          // si → mi, el "cling" clásico
            float tn = t < 0.075f ? t : t - 0.075f;
            float env = Mathf.Exp(-tn * (t < 0.075f ? 20f : 9f)) * Mathf.Clamp01(t * 400f);
            d[i] = (Seno(f, t) * 0.55f + Seno(f * 2f, t) * 0.15f) * env;
        }
        return Crear("Moneda", d);
    }

    static AudioClip GenTemblor()
    {
        int n = (int)(SR * 0.4f);
        float[] d = new float[n];
        float filtro = 0f;
        System.Random r = new System.Random(7);
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SR;
            float ruido = (float)(r.NextDouble() * 2.0 - 1.0);
            filtro += (ruido - filtro) * 0.06f;                 // paso bajo: crujido grave
            float env = Mathf.Clamp01(t * 60f) * Mathf.Exp(-t * 7f);
            d[i] = (filtro * 2.2f + Seno(70f, t) * 0.25f) * env;
        }
        return Crear("Temblor", d);
    }

    static AudioClip GenTono(string nombre, float f, float dur, float vol)
    {
        int n = (int)(SR * dur);
        float[] d = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SR;
            float env = Mathf.Clamp01(t * 300f) * Mathf.Clamp01((dur - t) * 25f);
            d[i] = (Seno(f, t) * 0.7f + Seno(f * 2f, t) * 0.2f) * env * vol;
        }
        return Crear(nombre, d);
    }

    static AudioClip GenCaida()
    {
        float dur = 1.1f;
        int n = (int)(SR * dur);
        float[] d = new float[n];
        float fase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / SR;
            float f = Mathf.Lerp(620f, 90f, Mathf.Pow(t / dur, 0.7f)); // tono que cae
            fase += 2f * Mathf.PI * f / SR;
            float env = Mathf.Clamp01(t * 80f) * Mathf.Clamp01((dur - t) * 3f);
            float onda = Mathf.Sin(fase) * 0.6f + Mathf.Sign(Mathf.Sin(fase)) * 0.12f;
            d[i] = onda * env * 0.6f;
        }
        return Crear("Caida", d);
    }

    // Fanfarria corta: do-mi-sol-do subiendo
    static AudioClip GenHito()
    {
        int[] notas = { 72, 76, 79, 84 };
        float paso = 0.08f;
        int n = (int)(SR * (paso * notas.Length + 0.4f));
        float[] d = new float[n];
        for (int k = 0; k < notas.Length; k++)
        {
            float f = Midi(notas[k]);
            int i0 = (int)(k * paso * SR);
            for (int i = i0; i < n; i++)
            {
                float t = (float)(i - i0) / SR;
                float env = Mathf.Clamp01(t * 300f) * Mathf.Exp(-t * (k == notas.Length - 1 ? 5f : 14f));
                d[i] += (Seno(f, t) * 0.4f + Seno(f * 2f, t) * 0.12f) * env;
            }
        }
        return Crear("Hito", d);
    }

    static float Midi(int m) => 440f * Mathf.Pow(2f, (m - 69) / 12f);

    static AudioClip GenMusica()
    {
        // Am – F – C – G, arpegio en corcheas a 120 bpm (8 s en bucle)
        int[][] acordes = {
            new[] { 57, 60, 64, 69 },
            new[] { 53, 57, 60, 65 },
            new[] { 60, 64, 67, 72 },
            new[] { 55, 59, 62, 67 }
        };
        int[] patron = { 0, 1, 2, 3, 2, 1, 2, 3 };
        float corchea = 0.25f;
        float total = acordes.Length * patron.Length * corchea;
        int n = (int)(SR * total);
        float[] d = new float[n];

        for (int a = 0; a < acordes.Length; a++)
        {
            for (int p = 0; p < patron.Length; p++)
            {
                float inicio = (a * patron.Length + p) * corchea;
                Nota(d, inicio, 0.5f, Midi(acordes[a][patron[p]] + 12), 0.18f, 7f);   // arpegio
                if (p % 2 == 0)
                    Nota(d, inicio, 0.5f, Midi(acordes[a][0] - 12), 0.22f, 4f);       // bajo
            }
        }
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(d[i], -1f, 1f);
        return Crear("Musica", d);
    }

    static void Nota(float[] d, float inicio, float dur, float f, float vol, float caida)
    {
        int i0 = (int)(inicio * SR);
        int len = (int)(dur * SR);
        for (int k = 0; k < len; k++)
        {
            int i = (i0 + k) % d.Length;    // la cola da la vuelta: bucle sin cortes
            float t = (float)k / SR;
            float env = Mathf.Clamp01(t * 200f) * Mathf.Exp(-t * caida);
            d[i] += (Seno(f, t) + Seno(f * 2f, t) * 0.25f) * env * vol;
        }
    }
}
