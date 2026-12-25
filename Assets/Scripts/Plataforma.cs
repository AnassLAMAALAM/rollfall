using System.Collections;
using UnityEngine;

// Va en el Prefab Plataforma (Rigidbody con Is Kinematic).
[RequireComponent(typeof(Rigidbody))]
public class Plataforma : MonoBehaviour
{
    public float distanciaParaCaer = 2f;  // m de margen
    public float tiempoTemblor = 0.4f;    // s de aviso
    public float fuerzaTemblor = 0.05f;   // m que se mueve
    public Color colorAviso = new Color(1f, 0.25f, 0.2f);  // color mientras tiembla

    [Header("Efecto: sube desde el vacío")]
    public float distanciaSubir = 45f;    // empieza a subir cuando la bola está a esta distancia
    public float profundidad = 8f;        // m por debajo de su sitio
    public float rapidezSubida = 7f;

    private Transform bola;
    private Rigidbody rb;
    private bool cayendo = false;
    private bool colocada = false;
    private float yFinal;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        bola = GameObject.FindWithTag("Player").transform;

        // Las lejanas empiezan abajo y subirán al acercarse la bola
        yFinal = transform.position.y;
        if (bola.position.z < transform.position.z - distanciaSubir)
            transform.position += Vector3.down * profundidad;
        else
            colocada = true;
    }

    void Update()
    {
        if (!colocada)
        {
            if (bola.position.z > transform.position.z - distanciaSubir)
            {
                Vector3 p = transform.position;
                p.y = Mathf.Lerp(p.y, yFinal, rapidezSubida * Time.deltaTime);
                if (Mathf.Abs(p.y - yFinal) < 0.02f) { p.y = yFinal; colocada = true; }
                transform.position = p;
            }
            return;
        }

        if (cayendo) return;
        // ¿La bola ya la ha dejado atrás?
        float limite = transform.position.z + distanciaParaCaer;
        if (bola.position.z > limite)
            StartCoroutine(Caer());
    }

    IEnumerator Caer()
    {
        cayendo = true;

        // Feedback: pasa a rojo y cruje al empezar a temblar
        Renderer r = GetComponent<Renderer>();
        Color original = r.material.color;
        Sonidos.Temblor();

        // Temblar antes de caer, para que se vea venir
        Vector3 origen = transform.position;
        float t = 0f;
        while (t < tiempoTemblor)
        {
            r.material.color = Color.Lerp(original, colorAviso, t / tiempoTemblor);
            Vector3 azar = Random.insideUnitSphere;
            transform.position = origen + azar * fuerzaTemblor;
            t += Time.deltaTime;
            yield return null; // sigue el próximo fotograma
        }
        r.material.color = colorAviso;
        transform.position = origen;
        rb.isKinematic = false; // ahora manda la física
        rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.VelocityChange);
        Destroy(gameObject, 3f);
    }
}
