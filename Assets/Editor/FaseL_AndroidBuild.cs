#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Build de APK Android de un solo clic. Configura Player Settings para movil
/// (orientacion horizontal, package name, IL2CPP + ARM64), switchea plataforma
/// si hace falta, buildea el .apk y abre la carpeta.
/// </summary>
public static class FaseL_AndroidBuild
{
    private const string PRODUCT_NAME = "Momias del Grito";
    private const string COMPANY_NAME = "Oropeza & Balderas";
    private const string PACKAGE_NAME = "com.oropezabalderas.momiasdelgrito";

    private static readonly string[] ESCENAS_EN_ORDEN = new string[]
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Historia.unity",
        "Assets/Scenes/Nivel1_Museo.unity",
        "Assets/Scenes/Nivel2_Alhondiga.unity",
        "Assets/Scenes/Nivel3_Callejones.unity",
        "Assets/Scenes/Nivel4_Parroquia.unity",
    };

    [MenuItem("Momias/📱 BUILD APK ANDROID (un clic)", priority = 1)]
    public static void BuildApk()
    {
        // 1. Switch de plataforma si no estamos en Android
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            bool ok = EditorUtility.DisplayDialog(
                "Build APK",
                "Necesito cambiar la plataforma a Android (5-15 min la primera vez).\n\n" +
                "IMPORTANTE: requiere tener instalado 'Android Build Support' (con SDK, NDK y JDK) " +
                "en Unity Hub. Si no lo tienes, instalalo primero.\n\n¿Cambio la plataforma?",
                "Si, continuar", "Cancelar");
            if (!ok) return;
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUtility.DisplayDialog(
                "Switch listo",
                "Plataforma ya es Android.\n\nVuelve a darle clic a 'Momias → 📱 BUILD APK ANDROID' para arrancar el build real.",
                "OK");
            return;
        }

        if (EditorSceneManager.GetActiveScene().isDirty)
            EditorSceneManager.SaveOpenScenes();

        AplicarPlayerSettingsAndroid();
        AplicarBuildSettings();

        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds/Android");
        if (!Directory.Exists(outputDir)) Directory.CreateDirectory(outputDir);
        string apkPath = Path.Combine(outputDir, "MomiasDelGrito.apk");

        var opciones = new BuildPlayerOptions
        {
            scenes = ESCENAS_EN_ORDEN,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log("[Fase L] Build APK arrancando → " + apkPath);
        BuildReport report = BuildPipeline.BuildPlayer(opciones);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            float mb = summary.totalSize / 1024f / 1024f;
            int seg = (int)summary.totalTime.TotalSeconds;
            string msg = $"✅ APK LISTO\n\n" +
                         $"Tamaño: {mb:F1} MB\n" +
                         $"Tiempo: {seg / 60}m {seg % 60}s\n\n" +
                         $"Archivo: Builds/Android/MomiasDelGrito.apk\n\n" +
                         $"Pasalo a un celular Android (cable/Drive/WhatsApp), abrelo e instala " +
                         $"(activa 'Instalar de fuentes desconocidas' si lo pide). El APK esta firmado " +
                         $"en modo debug, se instala sin problema.";
            EditorUtility.DisplayDialog("Build APK", msg, "Abrir carpeta");
            EditorUtility.RevealInFinder(outputDir);
        }
        else
        {
            EditorUtility.DisplayDialog(
                "❌ APK FALLO",
                $"Resultado: {summary.result}\nErrores: {summary.totalErrors}\n\n" +
                $"Causa comun: falta instalar Android SDK/NDK/JDK en Unity Hub.\nRevisa la Console y mandame el error.",
                "OK");
        }
    }

    private static void AplicarPlayerSettingsAndroid()
    {
        PlayerSettings.productName = PRODUCT_NAME;
        PlayerSettings.companyName = COMPANY_NAME;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, PACKAGE_NAME);

        // Orientacion horizontal (el juego es landscape)
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        // Compatibilidad: IL2CPP + ARM64 (lo que piden los celulares modernos)
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // API levels: min 23 (Android 6) target automatico
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        // Icono (reusa el que ya pusimos)
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Sprites/UI/Icon/icon_1024.png");
        if (icon != null)
            PlayerSettings.SetIcons(NamedBuildTarget.Android, new Texture2D[] { icon }, IconKind.Any);

        AssetDatabase.SaveAssets();
    }

    private static void AplicarBuildSettings()
    {
        var lista = new System.Collections.Generic.List<EditorBuildSettingsScene>();
        foreach (var ruta in ESCENAS_EN_ORDEN)
            if (File.Exists(ruta)) lista.Add(new EditorBuildSettingsScene(ruta, true));
        EditorBuildSettings.scenes = lista.ToArray();
    }
}
#endif
