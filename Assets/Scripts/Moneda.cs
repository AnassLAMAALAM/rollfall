using UnityEngine;

// Función nueva 1. Va en el Prefab Moneda (un Collider con Is Trigger marcado).
public class Moneda : MonoBehaviour
{
    public int puntos = 10;
    public float giro = 180f;        // grados por segundo
    public float flotar = 0.15f;     // m arriba y abajo
    public Color colorEstallido = new Color(1f, 0.82f, 0.2f);

    private Transform bola;
    private float yBase;
    private float desfase;

    void Start()
    {
        bola = GameObject.FindWithTag("Player").transform;
        yBase = transform.position.y;
        desfase = Random.value * 10f;
    }

    void Update()
    {
        // Girar y flotar para que llame la atención
        transform.Rotate(0f, giro * Time.deltaTime, 0f, Space.World);
        Vector3 p = transform.position;
        p.y = yBase + Mathf.Sin((Time.time + desfase) * 3f) * flotar;
        transform.position = p;

        // Si la bola ya la ha dejado atrás, sobra
        if (bola.position.z > transform.position.z + 5f)
            Destroy(gameObject);
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;

        GestorJuego gestor = FindFirstObjectByType<GestorJuego>();
        if (gestor != null) gestor.SumarPuntos(puntos);

        Sonidos.Moneda();
        Efectos.Estallido(transform.position, colorEstallido);
        Efectos.TextoFlotante(transform.position + Vector3.up * 0.8f, "+" + puntos, colorEstallido);
        Efectos.Destello(colorEstallido, 0.12f, 0.25f);
        Destroy(gameObject);
    }
}
