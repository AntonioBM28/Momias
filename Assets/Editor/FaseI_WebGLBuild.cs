#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Build WebGL completo de un solo clic: configura todo, switchea plataforma si hace falta,
/// buildea y abre la carpeta. El usuario solo elige una opcion y espera.
/// </summary>
public static class FaseI_WebGLBuild
{
    private const string PRODUCT_NAME = "Momias del Grito";
    private const string COMPANY_NAME = "Cristian Oropeza & Antonio Balderas";
    private const int RES_WIDTH = 1280;
    private const int RES_HEIGHT = 720;

    private static readonly string[] ESCENAS_EN_ORDEN = new string[]
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Historia.unity",      // cutscenes (intro, interludios, final) de Antonio
        "Assets/Scenes/Nivel1_Museo.unity",
        "Assets/Scenes/Nivel2_Alhondiga.unity",
        "Assets/Scenes/Nivel3_Callejones.unity",
        "Assets/Scenes/Nivel4_Parroquia.unity",
    };

    // ===================== MENU UNICO (lo que usa el usuario) =====================

    [MenuItem("Momias/🚀 BUILD WEB COMPLETO (un clic, 10-20 min)", priority = 0)]
    public static void BuildWebCompleto()
    {
        // 1. Switch de plataforma si no estamos en WebGL
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            bool ok = EditorUtility.DisplayDialog(
                "Build Web",
                "Primero necesito cambiar la plataforma a WebGL (5-15 min la primera vez).\n\n¿Lo hago?",
                "Si, continuar", "Cancelar");
            if (!ok) return;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
            // Despues del switch el dominio de scripts se recarga, por lo que este menu se
            // tendra que volver a ejecutar. Avisamos al usuario.
            EditorUtility.DisplayDialog(
                "Switch listo",
                "La plataforma ya es WebGL.\n\nAhora vuelve a darle clic a 'Momias → 🚀 BUILD WEB COMPLETO' para que arranque el build real.",
                "OK");
            return;
        }

        // 2. Guardar escena activa si tiene cambios
        if (EditorSceneManager.GetActiveScene().isDirty)
            EditorSceneManager.SaveOpenScenes();

        // 3. Player Settings
        AplicarPlayerSettings();

        // 4. Build Settings con las 5 escenas en orden
        AplicarBuildSettings();

        // 5. Preparar carpeta de salida
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds/Web");
        if (Directory.Exists(outputDir))
        {
            // Limpiar builds previos para evitar basura
            try { Directory.Delete(outputDir, true); } catch { }
        }
        Directory.CreateDirectory(outputDir);

        // 6. Build
        var opciones = new BuildPlayerOptions
        {
            scenes = ESCENAS_EN_ORDEN,
            locationPathName = outputDir,
            target = BuildTarget.WebGL,
            // AutoRunPlayer: al terminar, Unity levanta un server local y abre el navegador solo.
            options = BuildOptions.AutoRunPlayer
        };

        Debug.Log("[Fase I] Build WebGL arrancando → " + outputDir);
        BuildReport report = BuildPipeline.BuildPlayer(opciones);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            float mb = summary.totalSize / 1024f / 1024f;
            int seg = (int)summary.totalTime.TotalSeconds;

            string msg = $"✅ BUILD LISTO\n\n" +
                         $"Tamaño: {mb:F1} MB\n" +
                         $"Tiempo: {seg / 60}m {seg % 60}s\n\n" +
                         $"El juego se va a ABRIR SOLO en tu navegador en unos segundos.\n" +
                         $"Si no abre, dale clic a la pestaña que se cargo.\n\n" +
                         $"Cuando confirmes que corre, lo subimos a itch.io.";
            EditorUtility.DisplayDialog("Build Web completo", msg, "OK");
        }
        else
        {
            EditorUtility.DisplayDialog(
                "❌ BUILD FALLO",
                $"Resultado: {summary.result}\nErrores: {summary.totalErrors}\n\nRevisa la Console y mandame el error en rojo.",
                "OK");
        }
    }

    // ===================== Helpers internos =====================

    private static void AplicarPlayerSettings()
    {
        PlayerSettings.productName = PRODUCT_NAME;
        PlayerSettings.companyName = COMPANY_NAME;
        PlayerSettings.defaultWebScreenWidth = RES_WIDTH;
        PlayerSettings.defaultWebScreenHeight = RES_HEIGHT;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
        PlayerSettings.WebGL.memorySize = 512;
        PlayerSettings.colorSpace = ColorSpace.Linear;
        AssetDatabase.SaveAssets();
    }

    private static void AplicarBuildSettings()
    {
        var lista = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        foreach (var ruta in ESCENAS_EN_ORDEN)
        {
            if (File.Exists(ruta))
                lista.Add(new EditorBuildSettingsScene(ruta, true));
            else
                Debug.LogWarning("[Fase I] No existe escena: " + ruta);
        }
        EditorBuildSettings.scenes = lista.ToArray();
    }

    // ===================== Menu secundario (por si hay que debuggear) =====================

    [MenuItem("Momias/Fase I (debug)/Abrir carpeta Builds-Web")]
    public static void AbrirCarpetaBuilds()
    {
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds/Web");
        if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);
        EditorUtility.RevealInFinder(outputDir);
    }
}
#endif
