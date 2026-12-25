using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Efectos visuales creados por código. Va en el objeto "Efectos".
//   Efectos.Estallido(pos, color)        -> chispas
//   Efectos.TextoFlotante(pos, "+10", c) -> texto que sube y se desvanece
//   Efectos.Destello(color, fuerza)      -> destello de pantalla
public class Efectos : MonoBehaviour
{
    public static Efectos I;
    public Material materialParticula;
    public Image destello;   // imagen a pantalla completa, transparente

    void Awake()
    {
        I = this;
        if (destello != null) destello.color = new Color(1f, 1f, 1f, 0f);
    }

    // ---------- Chispas ----------
    public static void Estallido(Vector3 pos, Color color, int cantidad = 24)
    {
        if (I == null) return;

        GameObject go = new GameObject("Estallido");
        go.transform.position = pos;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startColor = color;
        main.gravityModifier = 0.8f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)cantidad) });

        var forma = ps.shape;
        forma.shapeType = ParticleSystemShapeType.Sphere;
        forma.radius = 0.2f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(color, 0.3f), new GradientColorKey(color, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
        col.color = g;

        var tam = ps.sizeOverLifetime;
        tam.enabled = true;
        tam.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
        if (I.materialParticula != null) r.sharedMaterial = I.materialParticula;

        ps.Play();
        Destroy(go, 1.5f);
    }

    // ---------- Texto flotante ----------
    public static void TextoFlotante(Vector3 pos, string texto, Color color, float tam = 6f)
    {
        if (I == null) return;
        GameObject go = new GameObject("TextoFlotante");
        go.transform.position = pos;
        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = texto;
        t.fontSize = tam;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;
        t.outlineWidth = 0.2f;
        t.outlineColor = new Color32(20, 12, 30, 255);
        t.rectTransform.sizeDelta = new Vector2(12f, 3f);
        go.AddComponent<TextoFlotante>();
    }

    // ---------- Destello de pantalla ----------
    public static void Destello(Color color, float fuerza = 0.25f, float duracion = 0.35f)
    {
        if (I == null || I.destello == null) return;
        I.StopAllCoroutines();
        I.StartCoroutine(I.AnimarDestello(color, fuerza, duracion));
    }

    IEnumerator AnimarDestello(Color color, float fuerza, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            color.a = Mathf.Lerp(fuerza, 0f, t / duracion);
            destello.color = color;
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        color.a = 0f;
        destello.color = color;
    }
}
