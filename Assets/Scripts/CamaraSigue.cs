using UnityEngine;

// Va en la Main Camera.
public class CamaraSigue : MonoBehaviour
{
    public Transform bola;
    public Vector3 desplazamiento = new Vector3(0f, 4f, -7f);
    public float suavizado = 5f;

    [Header("Sensación de velocidad")]
    public float fovBase = 60f;
    public float fovMax = 78f;

    private Camera cam;
    private Bola bolaScript;
    private static float sacudida;

    // Llamar para que la cámara tiemble (p. ej. al caer)
    public static void Sacudir(float fuerza)
    {
        sacudida = Mathf.Max(sacudida, fuerza);
    }

    void Start()
    {
        sacudida = 0f;
        cam = GetComponent<Camera>();
        if (bola != null) bolaScript = bola.GetComponent<Bola>();
    }

    void LateUpdate()
    {
        Vector3 objetivo = bola.position + desplazamiento;
        objetivo.y = desplazamiento.y; // altura fija
        transform.position = Vector3.Lerp(transform.position,
            objetivo, suavizado * Time.deltaTime);
        transform.LookAt(bola.position + Vector3.forward * 3f);

        // Más rápido = campo de visión más abierto
        if (cam != null && bolaScript != null)
        {
            float k = Mathf.InverseLerp(8f, 20f, bolaScript.velocidadAvance);
            float fov = Mathf.Lerp(fovBase, fovMax, k);
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, 2f * Time.deltaTime);
        }

        // Sacudida
        if (sacudida > 0f)
        {
            transform.position += Random.insideUnitSphere * sacudida;
            sacudida = Mathf.MoveTowards(sacudida, 0f, Time.unscaledDeltaTime * 0.8f);
        }
    }
}
