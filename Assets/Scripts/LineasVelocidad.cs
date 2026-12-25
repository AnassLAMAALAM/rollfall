using UnityEngine;

// Líneas de velocidad que pasan junto a la cámara. Cuanto más rápido, más líneas.
// Va en un hijo de la Main Camera.
public class LineasVelocidad : MonoBehaviour
{
    public Bola bola;
    public float velocidadMin = 9f;    // por debajo: casi sin líneas
    public float velocidadMax = 20f;   // a partir de aquí: el máximo
    public float lineasMax = 140f;     // por segundo
    public Color color = new Color(0.65f, 0.85f, 1f, 0.45f);

    private ParticleSystem ps;
    private ParticleSystem.EmissionModule emision;

    void Start()
    {
        ps = gameObject.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.startLifetime = 0.6f;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.07f);
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 400;

        // Aparecen en una caja delante de la cámara...
        var forma = ps.shape;
        forma.shapeType = ParticleSystemShapeType.Box;
        forma.position = new Vector3(0f, 0f, 22f);
        forma.scale = new Vector3(16f, 9f, 2f);

        // ...y vuelan hacia ella muy rápido
        var vel = ps.velocityOverLifetime;
        vel.enabled = true;
        vel.space = ParticleSystemSimulationSpace.Local;
        vel.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        vel.y = new ParticleSystem.MinMaxCurve(0f, 0f);
        vel.z = new ParticleSystem.MinMaxCurve(-45f, -65f);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        ParticleSystemRenderer r = GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;   // estiradas: parecen rayas
        r.velocityScale = 0.04f;
        r.lengthScale = 1f;
        if (Efectos.I != null && Efectos.I.materialParticula != null)
            r.sharedMaterial = Efectos.I.materialParticula;

        emision = ps.emission;
        emision.rateOverTime = 0f;
        ps.Play();
    }

    void Update()
    {
        if (bola == null) return;
        float k = Mathf.InverseLerp(velocidadMin, velocidadMax, bola.velocidadAvance);
        emision.rateOverTime = Mathf.Lerp(8f, lineasMax, k);
    }
}
