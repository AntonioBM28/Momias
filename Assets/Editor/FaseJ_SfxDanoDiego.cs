#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Asigna el clip sfx_dano_diego a TODOS los AudioManager (en escenas y prefabs).
/// Resultado para el usuario: Diego hace sonido cada vez que recibe daño.
/// </summary>
public static class FaseJ_SfxDanoDiego
{
    private const string GUID_SFX_DANO_DIEGO = "cb39fb9bd8bb6f1408c1701e2d63abb9";

    private static readonly string[] ESCENAS = new string[]
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Nivel1_Museo.unity",
        "Assets/Scenes/Nivel2_Alhondiga.unity",
        "Assets/Scenes/Nivel3_Callejones.unity",
        "Assets/Scenes/Nivel4_Parroquia.unity",
    };

    [MenuItem("Momias/🔊 Diego hace sonido al recibir daño (un clic)")]
    public static void AsignarSonidoDanoDiego()
    {
        string ruta = AssetDatabase.GUIDToAssetPath(GUID_SFX_DANO_DIEGO);
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ruta);
        if (clip == null)
        {
            EditorUtility.DisplayDialog("Error", "No encontre sfx_dano_diego.mp3 en el proyecto.", "OK");
            return;
        }

        int asignados = 0;
        foreach (var esc in ESCENAS)
        {
            if (!System.IO.File.Exists(esc)) continue;
            var scene = EditorSceneManager.OpenScene(esc, OpenSceneMode.Single);

            // Buscar TODOS los AudioManager (incluyendo inactivos)
            AudioManager[] todos = Object.FindObjectsByType<AudioManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            bool escenaModificada = false;
            foreach (var am in todos)
            {
                SerializedObject so = new SerializedObject(am);
                SerializedProperty prop = so.FindProperty("sfxDanoDiego");
                if (prop == null) continue;
                prop.objectReferenceValue = clip;
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(am);
                asignados++;
                escenaModificada = true;
                Debug.Log($"[Fase J] Asignado en {esc} → {am.name}");
            }

            if (escenaModificada)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "✅ Diego ya hace sonido al dañarse",
            $"Sonido asignado en {asignados} AudioManager(s).\n\n" +
            "Para probarlo: entra a cualquier nivel y deja que una momia te pegue → debe sonar un 'ouch' al recibir daño.",
            "OK");
    }
}
#endif
