#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Construye la escena de la Bola Infinita automáticamente (pasos 1 a 6 de la sesión
// + monedas, cuenta atrás, pausa, diseño y sonido). Se ejecuta sola la primera vez.
// Para repetirla: menú BolaInfinita > Construir escena.
[InitializeOnLoad]
public static class ConstruirBolaInfinita
{
    const string Hecho = "BolaInfinita_EscenaConstruida_v3";

    static readonly Color Fondo = new Color(0.06f, 0.07f, 0.17f);

    static ConstruirBolaInfinita()
    {
        EditorApplication.delayCall += Comprobar;
    }

    static string ClaveProyecto => Hecho + "_" + Application.dataPath;

    static void Comprobar()
    {
        if (EditorPrefs.GetBool(ClaveProyecto, false)) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorApplication.delayCall += Comprobar;
            return;
        }
        Preparar();
    }

    [MenuItem("BolaInfinita/Construir escena")]
    static void Preparar()
    {
        if (!TmpImportado())
        {
            string paquete = BuscarPaqueteTmp();
            if (paquete != null)
            {
                Debug.Log("[BolaInfinita] Importando TMP Essentials...");
                AssetDatabase.importPackageCompleted += AlImportar;
                AssetDatabase.ImportPackage(paquete, false);
                return;
            }
        }
        Construir();
    }

    static void AlImportar(string nombre)
    {
        AssetDatabase.importPackageCompleted -= AlImportar;
        EditorApplication.delayCall += Construir;
    }

    static bool TmpImportado() => AssetDatabase.FindAssets("t:TMP_Settings").Length > 0;

    static string BuscarPaqueteTmp()
    {
        string[] rutas = {
            "Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",
            "Packages/com.unity.textmeshpro/Package Resources/TMP Essential Resources.unitypackage"
        };
        foreach (string r in rutas)
            if (File.Exists(Path.GetFullPath(r))) return Path.GetFullPath(r);
        return null;
    }

    static void Construir()
    {
        Carpeta("Assets", "Scripts");
        Carpeta("Assets", "Prefabs");
        Carpeta("Assets", "Materiales");

        // ---------- Materiales ----------
        Material matBola = Mat("Bola", new Color(1f, 0.45f, 0.08f), 0.85f, new Color(1f, 0.35f, 0.05f) * 1.6f);
        Material matPlat = Mat("Plataforma", new Color(0.2f, 0.75f, 0.9f), 0.55f, Color.black);
        Material matMoneda = Mat("Moneda", new Color(1f, 0.8f, 0.15f), 0.9f, new Color(1f, 0.7f, 0.1f) * 2.2f);
        Material matParticula = MatParticula();

        // ---------- Escena ----------
        var escena = EditorSceneManager.GetActiveScene();
        string rutaSample = "Assets/Scenes/SampleScene.unity";
        if (escena.path != rutaSample && File.Exists(rutaSample))
            escena = EditorSceneManager.OpenScene(rutaSample);

        foreach (string n in new[] { "Bola", "Plataforma", "Moneda", "Generador", "GestorJuego", "Canvas", "Efectos", "EventSystem", "LineasVelocidad" })
        {
            GameObject viejo = GameObject.Find(n);
            if (viejo != null) Object.DestroyImmediate(viejo);
        }

        // ---------- Ambiente: fondo, niebla, luces ----------
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Fondo;
        RenderSettings.fogStartDistance = 30f;
        RenderSettings.fogEndDistance = 95f;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.45f, 0.5f, 0.85f);
        RenderSettings.ambientEquatorColor = new Color(0.35f, 0.28f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.12f, 0.1f, 0.2f);

        Light sol = null;
        foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (l.type == LightType.Directional) sol = l;
        if (sol != null)
        {
            sol.color = new Color(1f, 0.9f, 0.8f);
            sol.intensity = 1.3f;
            sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
        }

        // ---------- Bola ----------
        GameObject bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bola.name = "Bola";
        bola.tag = "Player";
        bola.transform.position = new Vector3(0f, 1f, 0f);
        bola.GetComponent<Renderer>().sharedMaterial = matBola;
        Rigidbody rbBola = bola.AddComponent<Rigidbody>();
        rbBola.interpolation = RigidbodyInterpolation.Interpolate;
        rbBola.collisionDetectionMode = CollisionDetectionMode.Continuous;
        bola.AddComponent<Bola>();

        // Estela
        TrailRenderer estela = bola.AddComponent<TrailRenderer>();
        estela.time = 0.35f;
        estela.minVertexDistance = 0.1f;
        estela.widthCurve = new AnimationCurve(new Keyframe(0f, 0.8f), new Keyframe(1f, 0f));
        Gradient ge = new Gradient();
        ge.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.7f, 0.2f), 0f), new GradientColorKey(new Color(1f, 0.2f, 0.4f), 1f) },
            new[] { new GradientAlphaKey(0.75f, 0f), new GradientAlphaKey(0f, 1f) });
        estela.colorGradient = ge;
        estela.sharedMaterial = matParticula;
        estela.shadowCastingMode = ShadowCastingMode.Off;

        // Luz que acompaña a la bola
        GameObject luz = new GameObject("LuzBola");
        luz.transform.SetParent(bola.transform, false);
        Light lb = luz.AddComponent<Light>();
        lb.type = LightType.Point;
        lb.color = new Color(1f, 0.55f, 0.2f);
        lb.range = 5f;
        lb.intensity = 3f;

        // ---------- Prefab Plataforma ----------
        GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        plat.name = "Plataforma";
        plat.transform.localScale = new Vector3(3f, 0.5f, 4f);
        plat.GetComponent<Renderer>().sharedMaterial = matPlat;
        plat.AddComponent<Rigidbody>().isKinematic = true;
        plat.AddComponent<Plataforma>();
        GameObject prefabPlat = PrefabUtility.SaveAsPrefabAsset(plat, "Assets/Prefabs/Plataforma.prefab");
        Object.DestroyImmediate(plat);

        // ---------- Prefab Moneda ----------
        GameObject moneda = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        moneda.name = "Moneda";
        moneda.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        moneda.transform.localScale = new Vector3(0.6f, 0.05f, 0.6f);
        moneda.GetComponent<Renderer>().sharedMaterial = matMoneda;
        moneda.GetComponent<Collider>().isTrigger = true;
        moneda.AddComponent<Moneda>();
        GameObject prefabMoneda = PrefabUtility.SaveAsPrefabAsset(moneda, "Assets/Prefabs/Moneda.prefab");
        Object.DestroyImmediate(moneda);

        // ---------- Cámara ----------
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject goCam = new GameObject("Main Camera");
            goCam.tag = "MainCamera";
            cam = goCam.AddComponent<Camera>();
        }
        cam.transform.position = new Vector3(0f, 4f, -7f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Fondo;
        cam.farClipPlane = 150f;
        var datosCam = cam.GetUniversalAdditionalCameraData();
        if (datosCam != null)
        {
            datosCam.renderPostProcessing = true;
            datosCam.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
        }
        CamaraSigue sigue = cam.GetComponent<CamaraSigue>();
        if (sigue == null) sigue = cam.gameObject.AddComponent<CamaraSigue>();
        sigue.bola = bola.transform;

        // Líneas de velocidad pegadas a la cámara
        GameObject lineas = new GameObject("LineasVelocidad");
        lineas.transform.SetParent(cam.transform, false);
        lineas.AddComponent<LineasVelocidad>().bola = bola.GetComponent<Bola>();

        // ---------- Post-procesado: brillo (bloom) y viñeta ----------
        ConfigurarVolumen();

        // ---------- Generador ----------
        GameObject gen = new GameObject("Generador");
        GeneradorPlataformas g = gen.AddComponent<GeneradorPlataformas>();
        g.prefabPlataforma = prefabPlat;
        g.prefabMoneda = prefabMoneda;
        g.bola = bola.transform;

        // ---------- Sonido y partículas ----------
        GameObject efectos = new GameObject("Efectos");
        efectos.AddComponent<Sonidos>();
        Efectos ef = efectos.AddComponent<Efectos>();
        ef.materialParticula = matParticula;

        // ---------- Interfaz ----------
        GameObject goCanvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        goCanvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler esc = goCanvas.GetComponent<CanvasScaler>();
        esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        esc.referenceResolution = new Vector2(1920f, 1080f);
        esc.matchWidthOrHeight = 0.5f;

        // Panel oscuro para pausa y fin
        GameObject panel = new GameObject("PanelFin", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(goCanvas.transform, false);
        RectTransform rp = panel.GetComponent<RectTransform>();
        rp.anchorMin = Vector2.zero;
        rp.anchorMax = Vector2.one;
        rp.offsetMin = Vector2.zero;
        rp.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.03f, 0.03f, 0.1f, 0.6f);
        panel.GetComponent<Image>().raycastTarget = false;

        // Capa de destello a pantalla completa (transparente hasta que se usa)
        GameObject flash = new GameObject("Destello", typeof(RectTransform), typeof(Image));
        flash.transform.SetParent(goCanvas.transform, false);
        RectTransform rf = flash.GetComponent<RectTransform>();
        rf.anchorMin = Vector2.zero;
        rf.anchorMax = Vector2.one;
        rf.offsetMin = Vector2.zero;
        rf.offsetMax = Vector2.zero;
        flash.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
        flash.GetComponent<Image>().raycastTarget = false;
        ef.destello = flash.GetComponent<Image>();

        TextMeshProUGUI tDist = Texto("TextoDistancia", goCanvas.transform, 72f,
            new Vector2(0f, 1f), new Vector2(50f, -40f), new Vector2(1100f, 220f), TextAlignmentOptions.TopLeft);
        TextMeshProUGUI tFin = Texto("TextoFin", goCanvas.transform, 72f,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1600f, 600f), TextAlignmentOptions.Center);
        tDist.text = "0 m";
        tFin.text = "¡Has caído!";

        // ---------- Gestor del juego ----------
        GameObject gestorGo = new GameObject("GestorJuego");
        GestorJuego gestor = gestorGo.AddComponent<GestorJuego>();
        gestor.bola = bola.transform;
        gestor.textoDistancia = tDist;
        gestor.textoFin = tFin;
        gestor.panelFin = panel;

        EditorSceneManager.MarkSceneDirty(escena);
        EditorSceneManager.SaveScene(escena);

        // SampleScene en la lista de escenas (necesario para reiniciar con R)
        if (!string.IsNullOrEmpty(escena.path))
        {
            bool esta = false;
            foreach (var s in EditorBuildSettings.scenes) if (s.path == escena.path) esta = true;
            if (!esta)
            {
                var lista = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
                lista.Insert(0, new EditorBuildSettingsScene(escena.path, true));
                EditorBuildSettings.scenes = lista.ToArray();
            }
        }

        AssetDatabase.SaveAssets();
        EditorPrefs.SetBool(ClaveProyecto, true);
        Debug.Log("[BolaInfinita] Escena construida (v3: diseño + sonido + efectos). Pulsa Play.");
    }

    static void ConfigurarVolumen()
    {
        Volume vol = Object.FindFirstObjectByType<Volume>();
        if (vol == null)
        {
            GameObject gv = new GameObject("Global Volume");
            vol = gv.AddComponent<Volume>();
            vol.isGlobal = true;
        }
        VolumeProfile p = vol.sharedProfile;
        if (p == null)
        {
            p = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(p, "Assets/Materiales/PerfilVolumen.asset");
            vol.sharedProfile = p;
        }

        if (!p.TryGet(out Bloom bloom))
        {
            bloom = p.Add<Bloom>(true);
            if (AssetDatabase.Contains(p)) AssetDatabase.AddObjectToAsset(bloom, p);
        }
        bloom.active = true;
        bloom.threshold.Override(0.9f);
        bloom.intensity.Override(1.1f);
        bloom.scatter.Override(0.7f);

        if (!p.TryGet(out Vignette vin))
        {
            vin = p.Add<Vignette>(true);
            if (AssetDatabase.Contains(p)) AssetDatabase.AddObjectToAsset(vin, p);
        }
        vin.active = true;
        vin.intensity.Override(0.32f);
        vin.smoothness.Override(0.45f);

        if (!p.TryGet(out Tonemapping tm))
        {
            tm = p.Add<Tonemapping>(true);
            if (AssetDatabase.Contains(p)) AssetDatabase.AddObjectToAsset(tm, p);
        }
        tm.active = true;
        tm.mode.Override(TonemappingMode.Neutral);

        EditorUtility.SetDirty(p);
    }

    static void Carpeta(string padre, string nombre)
    {
        if (!AssetDatabase.IsValidFolder(padre + "/" + nombre))
            AssetDatabase.CreateFolder(padre, nombre);
    }

    static Material Mat(string nombre, Color color, float suavidad, Color emision)
    {
        string ruta = "Assets/Materiales/" + nombre + ".mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, ruta);
        }
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        m.color = color;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", suavidad);
        if (emision.maxColorComponent > 0f && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emision);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    // Material transparente con un círculo suave, para estela y partículas
    static Material MatParticula()
    {
        string rutaTex = "Assets/Materiales/Circulo.asset";
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(rutaTex);
        if (tex == null)
        {
            int n = 64;
            tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
                }
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            AssetDatabase.CreateAsset(tex, rutaTex);
        }

        string ruta = "Assets/Materiales/Particula.mat";
        Material m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (m == null)
        {
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, ruta);
        }
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        m.mainTexture = tex;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", Color.white);
        // Transparente con mezcla aditiva para que brille
        if (m.HasProperty("_Surface"))
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 2f);   // 2 = Additive
            m.SetOverrideTag("RenderType", "Transparent");
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.One);
            m.SetInt("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static TextMeshProUGUI Texto(string nombre, Transform padre, float tam,
        Vector2 ancla, Vector2 pos, Vector2 caja, TextAlignmentOptions alin)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.pivot = ancla;
        rt.anchoredPosition = pos;
        rt.sizeDelta = caja;
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (t.font == null && TMP_Settings.defaultFontAsset != null) t.font = TMP_Settings.defaultFontAsset;
        t.fontSize = tam;
        t.fontStyle = FontStyles.Bold;
        t.color = Color.white;
        t.alignment = alin;
        t.richText = true;
        t.raycastTarget = false;
        return t;
    }
}
#endif
