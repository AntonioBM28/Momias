#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Arma el Canvas de controles moviles (joystick virtual + botones Saltar/Atacar/Pausa/Campana)
/// con sprites pixel art custom y lo inyecta en las 4 escenas de gameplay.
/// Idempotente: si ya existe, lo recrea.
/// </summary>
public static class FaseH_MobileControls
{
    private const string MOBILE_ROOT_NAME = "MobileControls";
    private const string SPRITE_PATH = "Assets/Sprites/UI/Mobile/";

    private static readonly string[] ESCENAS = new string[]
    {
        "Assets/Scenes/Nivel1_Museo.unity",
        "Assets/Scenes/Nivel2_Alhondiga.unity",
        "Assets/Scenes/Nivel3_Callejones.unity",
        "Assets/Scenes/Nivel4_Parroquia.unity",
    };

    [MenuItem("Momias/Fase H/0. Configurar import de sprites (una vez)")]
    public static void ConfigurarImportSprites()
    {
        string[] files = System.IO.Directory.GetFiles(SPRITE_PATH, "*.png");
        int ok = 0;
        foreach (var f in files)
        {
            string ruta = f.Replace("\\", "/");
            TextureImporter ti = AssetImporter.GetAtPath(ruta) as TextureImporter;
            if (ti == null) continue;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Point;         // pixel art: sin filtro
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.spritePixelsPerUnit = 100;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
            ok++;
        }
        Debug.Log($"[FaseH] Reimport configurado para {ok} sprites en {SPRITE_PATH}");
    }

    [MenuItem("Momias/Fase H/1. Build MobileControls en TODAS las escenas")]
    public static void BuildEnTodasLasEscenas()
    {
        ConfigurarImportSprites();
        int ok = 0, falta = 0;
        foreach (var ruta in ESCENAS)
        {
            if (!System.IO.File.Exists(ruta)) { Debug.LogWarning("No existe: " + ruta); falta++; continue; }
            var scene = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            BuildEnEscenaAbierta();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            ok++;
        }
        Debug.Log($"[FaseH] MobileControls construido en {ok} escenas ({falta} no encontradas).");
    }

    [MenuItem("Momias/Fase H/2. Build MobileControls en escena activa")]
    public static void BuildEnEscenaAbierta()
    {
        var previo = GameObject.Find(MOBILE_ROOT_NAME);
        if (previo != null) Object.DestroyImmediate(previo);

        EnsureEventSystem();

        var root = new GameObject(MOBILE_ROOT_NAME);
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();

        var mobileInput = root.AddComponent<MobileInput>();
        root.AddComponent<MobileControlsAutoToggle>();

        // Cargar sprites custom
        var sprJoystickPad = LoadSprite("joystick_pad.png");
        var sprJoystickStick = LoadSprite("joystick_stick.png");
        var sprAtacar = LoadSprite("btn_atacar.png");
        var sprSaltar = LoadSprite("btn_saltar.png");
        var sprPausa = LoadSprite("btn_pausa.png");
        var sprCampana = LoadSprite("btn_campana.png");

        // --- Joystick izquierdo (igual, el user dijo que ya esta bien) ---
        var padGO = CreateSpriteImage(root.transform, "JoystickPad", sprJoystickPad, new Vector2(220, 220));
        AnchorBottomLeft(padGO, new Vector2(160, 160));
        var stickGO = CreateSpriteImage(padGO.transform, "JoystickStick", sprJoystickStick, new Vector2(95, 95));
        AnchorCenter(stickGO);
        var joystick = padGO.AddComponent<VirtualJoystick>();
        SerializeField(joystick, "stick", stickGO.GetComponent<RectTransform>());

        // --- Boton ATACAR (dorado grande, abajo-der) ---
        var btnAtacar = CreateActionButton(root.transform, "BtnAtacar", sprAtacar,
            MobileActionButton.AccionTipo.Atacar, 170);
        AnchorBottomRight(btnAtacar, new Vector2(140, 140));

        // --- Boton SALTAR (azul, arriba-izq del atacar, como fighting game) ---
        var btnSaltar = CreateActionButton(root.transform, "BtnSaltar", sprSaltar,
            MobileActionButton.AccionTipo.Saltar, 140);
        AnchorBottomRight(btnSaltar, new Vector2(300, 240));

        // --- Boton PAUSA (chico, arriba-der) ---
        var btnPausa = CreateActionButton(root.transform, "BtnPausa", sprPausa,
            MobileActionButton.AccionTipo.Pausa, 85);
        AnchorTopRight(btnPausa, new Vector2(70, 70));

        // Boton CAMPANA removido: ahora el jugador toca el sprite mundial de la Campana
        // Sagrada directamente para recogerla (ver SacredBell.cs).

        Debug.Log("[FaseH] MobileControls construido en " + SceneManager.GetActiveScene().name);
    }

    // ================= Helpers =================

    private static Sprite LoadSprite(string filename)
    {
        string ruta = SPRITE_PATH + filename;
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        if (s == null) Debug.LogWarning("[FaseH] No cargo sprite: " + ruta);
        return s;
    }

    private static GameObject CreateSpriteImage(Transform parent, string nombre, Sprite sprite, Vector2 size)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.preserveAspect = true;
        go.GetComponent<RectTransform>().sizeDelta = size;
        return go;
    }

    private static GameObject CreateActionButton(Transform parent, string nombre, Sprite sprite,
        MobileActionButton.AccionTipo accion, float size)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.preserveAspect = true;
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        var btn = go.AddComponent<MobileActionButton>();
        SerializeField(btn, "accion", (int)accion);
        // Tuning: para botones con sprite propio, usar alpha completo
        SerializeField(btn, "alphaIdle", 0.75f);
        SerializeField(btn, "alphaPressed", 0.5f);
        return go;
    }

    private static void AnchorBottomLeft(GameObject go, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
    }
    private static void AnchorBottomRight(GameObject go, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(1, 0);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-pos.x, pos.y);
    }
    private static void AnchorTopRight(GameObject go, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-pos.x, -pos.y);
    }
    private static void AnchorBottomCenter(GameObject go, Vector2 pos)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
    }
    private static void AnchorCenter(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }

    private static void SerializeField(Object target, string fieldName, Object value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop != null) { prop.objectReferenceValue = value; so.ApplyModifiedProperties(); }
    }
    private static void SerializeField(Object target, string fieldName, int value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop != null) { prop.intValue = value; so.ApplyModifiedProperties(); }
    }
    private static void SerializeField(Object target, string fieldName, float value)
    {
        var so = new SerializedObject(target);
        var prop = so.FindProperty(fieldName);
        if (prop != null) { prop.floatValue = value; so.ApplyModifiedProperties(); }
    }

    private static void EnsureEventSystem()
    {
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
            Debug.Log("[FaseH] Creado EventSystem (no existia).");
        }
    }
}
#endif
