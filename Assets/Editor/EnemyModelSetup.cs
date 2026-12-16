using UnityEditor;
using UnityEngine;

// Menu: MURP > Put Models On Enemies
// Puts the real Duck and ClothBlob models into their existing prefabs (as a child called "Model")
// and switches off the placeholder shapes. The prefabs keep their colliders, Rigidbody,
// EnemyAI and EnemyHealth, so every enemy already placed in a scene updates automatically.
// The placeholder pieces are only switched off, not deleted, so this is easy to undo.
public static class EnemyModelSetup
{
    [MenuItem("MURP/Put Models On Enemies")]
    public static void PutModelsOnEnemies()
    {
        Swap("Assets/PreFabs/Duck.prefab", "Assets/Models/Characters/Duck/Duck.fbx");
        Swap("Assets/PreFabs/ClothBlob.prefab", "Assets/Models/Characters/ClothBlob/ClothBlob.fbx");
        AssetDatabase.SaveAssets();
    }

    static void Swap(string prefabPath, string modelPath)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (model == null)
        {
            Debug.LogError("Model not found: " + modelPath);
            return;
        }

        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var existing = root.transform.Find("Model");
            if (existing == null)
            {
                // Switch off the placeholder primitives (EnemyAI only flashes active renderers)
                foreach (Transform child in root.transform)
                    child.gameObject.SetActive(false);

                existing = ((GameObject)PrefabUtility.InstantiatePrefab(model, root.transform)).transform;
                existing.name = "Model";
            }

            // Models are built with their feet at 0. Keep the model's own rotation and scale:
            // Unity stores the Blender-to-Unity axis conversion (a 90 degree tilt) there.
            existing.localPosition = Vector3.zero;
            existing.localRotation = model.transform.localRotation;
            existing.localScale = model.transform.localScale;

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Debug.Log("Put " + model.name + " model on " + prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
