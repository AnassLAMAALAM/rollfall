using TMPro;
using UnityEngine;

// Texto 3D que sube, mira a la cámara y se desvanece ("+10", "100 m!").
// Lo crea Efectos.TextoFlotante(); no hace falta ponerlo a mano.
public class TextoFlotante : MonoBehaviour
{
    public float duracion = 0.9f;
    public float subida = 1.6f;

    private TextMeshPro tmp;
    private Vector3 inicio;
    private Color color;
    private float t;

    void Start()
    {
        tmp = GetComponent<TextMeshPro>();
        inicio = transform.position;
        color = tmp.color;
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        float k = t / duracion;

        // Sube frenando y crece un poco al principio
        float sube = 1f - (1f - k) * (1f - k);
        transform.position = inicio + Vector3.up * subida * sube;
        float escala = k < 0.15f ? Mathf.Lerp(0.5f, 1.2f, k / 0.15f) : Mathf.Lerp(1.2f, 1f, (k - 0.15f) / 0.85f);
        transform.localScale = Vector3.one * escala;

        // Siempre de cara a la cámara
        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;

        // Se desvanece en la segunda mitad
        Color c = color;
        c.a = k < 0.5f ? 1f : Mathf.Lerp(1f, 0f, (k - 0.5f) / 0.5f);
        tmp.color = c;

        if (k >= 1f) Destroy(gameObject);
    }
}
