using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Va en un objeto vacío llamado GestorJuego.
// Incluye: monedas (función 1) y cuenta atrás + pausa (función 2), con sonido.
public class GestorJuego : MonoBehaviour
{
    public Transform bola;
    public TMP_Text textoDistancia;
    public TMP_Text textoFin;          // texto central: cuenta atrás, pausa y fin
    public GameObject panelFin;        // fondo oscuro detrás del texto (opcional)
    public float alturaDeCaida = -5f;
    public int segundosCuentaAtras = 3;

    private bool terminado = false;
    private bool jugando = false;       // false durante la cuenta atrás
    private bool pausado = false;
    private int puntosMonedas = 0;
    private int record = 0;
    private bool cayendo = false;       // ya se ha salido del camino
    private int siguienteHito = 100;    // celebración cada 100 m

    const string Oro = "#FFD54A";

    void Start()
    {
        record = PlayerPrefs.GetInt("record", 0);
        Estilo(textoDistancia);
        Estilo(textoFin);
        MostrarPanel(false);
        textoFin.gameObject.SetActive(false);
        StartCoroutine(CuentaAtras());
    }

    static void Estilo(TMP_Text t)
    {
        if (t == null) return;
        t.color = Color.white;
        t.outlineWidth = 0.22f;
        t.outlineColor = new Color32(10, 12, 30, 255);
    }

    void MostrarPanel(bool v)
    {
        if (panelFin != null) panelFin.SetActive(v);
    }

    // Función nueva 2a: 3, 2, 1, ¡Ya!
    IEnumerator CuentaAtras()
    {
        Time.timeScale = 0f;  // todo quieto (la física no avanza)
        textoFin.gameObject.SetActive(true);
        for (int i = segundosCuentaAtras; i > 0; i--)
        {
            textoFin.text = "<size=250%>" + i + "</size>";
            Sonidos.Beep();
            yield return Pop(1f);
        }
        textoFin.text = "<size=200%><color=" + Oro + ">¡Ya!</color></size>";
        Sonidos.Ya();
        Sonidos.EmpezarMusica();
        Time.timeScale = 1f;
        jugando = true;
        yield return Pop(0.6f);
        if (!pausado && !terminado) textoFin.gameObject.SetActive(false);
    }

    // Efecto "pop": el texto aparece grande y se encoge a su tamaño
    IEnumerator Pop(float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            float k = Mathf.Clamp01(t / 0.25f);
            float escala = Mathf.Lerp(1.8f, 1f, 1f - (1f - k) * (1f - k));
            textoFin.transform.localScale = Vector3.one * escala;
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        textoFin.transform.localScale = Vector3.one;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        if (terminado)
        {
            if (teclado.rKey.wasPressedThisFrame)
            {
                Time.timeScale = 1f;
                int indice = SceneManager.GetActiveScene().buildIndex;
                SceneManager.LoadScene(indice);
            }
            return;
        }

        if (!jugando) return;

        // Función nueva 2b: pausa con P o Esc
        if (!cayendo && (teclado.pKey.wasPressedThisFrame || teclado.escapeKey.wasPressedThisFrame))
            CambiarPausa();
        if (pausado) return;

        int metros = Mathf.FloorToInt(bola.position.z);

        // Efecto: celebración cada 100 m
        if (metros >= siguienteHito && !cayendo)
        {
            Efectos.TextoFlotante(bola.position + new Vector3(0f, 2.2f, 6f), siguienteHito + " m!", new Color(0.4f, 0.95f, 1f), 14f);
            Efectos.Destello(new Color(0.4f, 0.9f, 1f), 0.3f, 0.5f);
            Sonidos.Hito();
            StartCoroutine(Punch(textoDistancia.transform, 1.35f));
            siguienteHito += 100;
        }

        // Efecto: cámara lenta al salirse del camino
        if (!cayendo && bola.position.y < -0.3f)
        {
            cayendo = true;
            Sonidos.Caida();
            CamaraSigue.Sacudir(0.3f);
            StartCoroutine(CamaraLenta());
        }

        textoDistancia.text = metros + " m   <color=" + Oro + ">" + puntosMonedas + " pts</color>\n"
            + "<size=55%><alpha=#BB>Récord: " + record + "</size>";
        if (bola.position.y < alturaDeCaida)
            Terminar(metros);
    }

    void CambiarPausa()
    {
        pausado = !pausado;
        Time.timeScale = pausado ? 0f : 1f;
        Sonidos.Pausa();
        Sonidos.PausarMusica(pausado);
        textoFin.transform.localScale = Vector3.one;
        textoFin.text = "<size=130%>PAUSA</size>\n<size=60%>Pulsa P o Esc para seguir</size>";
        textoFin.gameObject.SetActive(pausado);
        MostrarPanel(pausado);
    }

    // La llama Moneda.cs al recoger una moneda
    public void SumarPuntos(int puntos)
    {
        if (terminado) return;
        puntosMonedas += puntos;
        StartCoroutine(Punch(textoDistancia.transform, 1.2f));
    }

    // Efecto "punch": el marcador crece de golpe y vuelve a su tamaño
    IEnumerator Punch(Transform tr, float maximo)
    {
        float t = 0f, dur = 0.25f;
        while (t < dur)
        {
            float k = t / dur;
            tr.localScale = Vector3.one * Mathf.Lerp(maximo, 1f, k * k);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        tr.localScale = Vector3.one;
    }

    // Efecto: todo a cámara lenta un momento, luego velocidad normal
    IEnumerator CamaraLenta()
    {
        Time.timeScale = 0.45f;
        yield return new WaitForSecondsRealtime(0.9f);
        if (!pausado) Time.timeScale = 1f;
    }

    void Terminar(int metros)
    {
        terminado = true;
        Sonidos.PararMusica();
        if (!cayendo) { Sonidos.Caida(); CamaraSigue.Sacudir(0.35f); }

        int total = metros + puntosMonedas;
        bool nuevo = total > record;
        if (nuevo)
        {
            record = total;
            PlayerPrefs.SetInt("record", record);
        }
        textoFin.transform.localScale = Vector3.one;
        textoFin.text = "<size=120%>¡Has caído!</size>\n"
            + "<size=70%>" + metros + " m  +  <color=" + Oro + ">" + puntosMonedas + " pts</color></size>\n"
            + (nuevo ? "<color=" + Oro + ">¡NUEVO RÉCORD! " + total + "</color>\n"
                     : "Total: " + total + "   ·   Récord: " + record + "\n")
            + "<size=60%><alpha=#CC>Pulsa R para reintentar</size>";
        textoFin.gameObject.SetActive(true);
        MostrarPanel(true);
    }
}
