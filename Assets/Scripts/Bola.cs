using UnityEngine;
using UnityEngine.InputSystem;

// Va en la Bola. Necesita un Rigidbody y la etiqueta Player.
[RequireComponent(typeof(Rigidbody))]
public class Bola : MonoBehaviour
{
    public float velocidadAvance = 8f;   // m/s hacia delante
    public float velocidadLateral = 6f;  // m/s a los lados
    public float aceleracion = 0.2f;     // m/s más cada s

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // 1. Leer el teclado: flechas o A y D
        float lado = 0f;
        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.leftArrowKey.isPressed || teclado.aKey.isPressed) lado = -1f;
            if (teclado.rightArrowKey.isPressed || teclado.dKey.isPressed) lado = 1f;
        }

        // 2. Cada vez un poco más rápido
        velocidadAvance += aceleracion * Time.fixedDeltaTime;

        // 3. Fijar X y Z; la Y la deja la gravedad
        Vector3 v = rb.linearVelocity;
        v.x = lado * velocidadLateral;
        v.z = velocidadAvance;
        rb.linearVelocity = v;
    }
}
