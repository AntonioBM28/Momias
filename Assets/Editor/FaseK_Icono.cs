#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Aplica el icono custom (campana sonica dorada) como icono del juego.
/// En WebGL esto se vuelve el favicon de la pestaña del navegador.
/// </summary>
public static class FaseK_Icono
{
    private const string ICON_PATH = "Assets/Sprites/UI/Icon/icon_1024.png";

    [MenuItem("Momias/🎨 Poner icono custom del juego (un clic)")]
    public static void AplicarIcono()
    {
        // Asegurar que el PNG este importado como Texture2D normal (no Sprite).
        TextureImporter ti = AssetImporter.GetAtPath(ICON_PATH) as TextureImporter;
        if (ti != null)
        {
            ti.textureType = TextureImporterType.Default;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
        }

        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ICON_PATH);
        if (icon == null)
        {
            EditorUtility.DisplayDialog("Error", "No encontre el icono en " + ICON_PATH, "OK");
            return;
        }

        // Icono por defecto (compartido por todas las plataformas, incluido WebGL)
        PlayerSettings.SetIcons(
            NamedBuildTarget.Unknown,
            new Texture2D[] { icon },
            IconKind.Any);

        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog(
            "✅ Icono aplicado",
            "El juego ya tiene la campana dorada como icono.\n\n" +
            "En el build web, esa campana aparece como el iconito de la pestaña del navegador.\n\n" +
            "(Se ve en el proximo build.)",
            "OK");
    }
}
#endif
