using UnityEngine;

// Va en un objeto vacío llamado Generador.
public class GeneradorPlataformas : MonoBehaviour
{
    public GameObject prefabPlataforma;
    public Transform bola;
    public int filasPorDelante = 25;  // siempre por delante
    public float largo = 4f;          // largo de cada una
    public float paso = 1.5f;         // desvío por fila
    public float limite = 4f;         // máximo a cada lado
    public int filasRectas = 5;       // las primeras, rectas

    [Header("Función nueva 1: monedas")]
    public GameObject prefabMoneda;            // opcional: si está vacío, no hay monedas
    [Range(0f, 1f)] public float probMoneda = 0.35f;
    public float alturaMoneda = 1f;            // m sobre la plataforma

    [Header("Diseño: color que cambia por el camino")]
    public float matizInicial = 0.55f;          // 0.55 = azul turquesa
    public float cambioMatiz = 0.006f;          // cuánto cambia por fila
    [Range(0f, 1f)] public float saturacion = 0.6f;
    [Range(0f, 1f)] public float brillo = 0.95f;

    private float siguienteZ = 0f;
    private float xActual = 0f;
    private int filasCreadas = 0;

    void Start()
    {
        for (int i = 0; i < filasPorDelante; i++)
            CrearFila();
    }

    void Update()
    {
        // Mientras falte camino delante, crear más
        float hasta = bola.position.z + filasPorDelante * largo;
        while (siguienteZ < hasta)
            CrearFila();
    }

    void CrearFila()
    {
        if (filasCreadas >= filasRectas)
        {
            int direccion = Random.Range(-1, 2); // -1, 0 o 1
            xActual = xActual + direccion * paso;
            xActual = Mathf.Clamp(xActual, -limite, limite);
        }
        Vector3 posicion = new Vector3(xActual, 0f, siguienteZ);
        GameObject plat = Instantiate(prefabPlataforma, posicion,
            Quaternion.identity, transform);

        // Cada fila, un color un poco distinto: arcoíris suave con franjas
        Renderer r = plat.GetComponent<Renderer>();
        if (r != null)
        {
            float matiz = Mathf.Repeat(matizInicial + filasCreadas * cambioMatiz, 1f);
            float b = brillo * (filasCreadas % 2 == 0 ? 1f : 0.85f);
            r.material.color = Color.HSVToRGB(matiz, saturacion, b);
        }

        // Moneda encima de algunas plataformas (no en las rectas del inicio)
        if (prefabMoneda != null && filasCreadas >= filasRectas
            && Random.value < probMoneda)
        {
            Vector3 posMoneda = posicion + Vector3.up * alturaMoneda;
            Instantiate(prefabMoneda, posMoneda,
                prefabMoneda.transform.rotation, transform);
        }

        siguienteZ += largo;
        filasCreadas++;
    }
}
