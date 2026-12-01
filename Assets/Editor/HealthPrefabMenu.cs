using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class HealthPrefabMenu
{
    [MenuItem("GameObject/Objetos de vida/Corazón", false, 10)]
    private static void AddHeart()
    {
        PlacePrefab("Assets/Prefabs/AgregarVida.prefab", 2f);
    }

    [MenuItem("GameObject/Objetos de vida/Pinchos", false, 11)]
    private static void AddSpikes()
    {
        PlacePrefab("Assets/Prefabs/QuitarVida.prefab", 4f);
    }

    private static void PlacePrefab(string path, float distance)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Objetos de vida", "Detén Play antes de agregar objetos a la escena.", "Aceptar");
            return;
        }

        StageUtility.GoToMainStage();
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        if (prefab == null)
        {
            Debug.LogError("No se pudo cargar el prefab: " + path);
            return;
        }

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        Undo.RegisterCreatedObjectUndo(instance, "Agregar " + prefab.name);

        PlayerHealth player = Object.FindFirstObjectByType<PlayerHealth>();
        Vector3 position = player != null
            ? player.transform.position + Vector3.right * distance
            : (SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero);
        position.z = 0f;
        instance.transform.position = position;
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        Selection.activeGameObject = instance;
        EditorSceneManager.MarkSceneDirty(scene);
        if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
    }
}
