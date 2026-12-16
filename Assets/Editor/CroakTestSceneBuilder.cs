using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: MURP > Build Croak Test Scene
// Creates Croak's Animator Controller, the Croak prefab, and a small test scene to preview him.
// Safe to run again: it rebuilds the controller, prefab and test scene from scratch.
public static class CroakTestSceneBuilder
{
    const string Folder = "Assets/Models/Characters/Croak";
    const string ControllerPath = Folder + "/Croak.controller";
    const string PrefabPath = Folder + "/Croak.prefab";
    const string ScenePath = "Assets/Scenes/CroakTest.unity";

    [MenuItem("MURP/Build Croak Test Scene")]
    public static void Build()
    {
        AnimationClip idle = LoadClip("Idle"), walk = LoadClip("Walk"), stab = LoadClip("Stab");
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/Croak.fbx");
        if (model == null || idle == null || walk == null || stab == null)
        {
            Debug.LogError("Croak files missing in " + Folder + " (need Croak.fbx, Croak@Idle, Croak@Walk, Croak@Stab).");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var controller = BuildController(idle, walk, stab);

        // Prefab: the model + Animator. This is what goes into the real level later.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var croak = (GameObject)PrefabUtility.InstantiatePrefab(model);
        croak.name = "Croak";
        var animator = croak.GetComponent<Animator>();
        if (animator == null) animator = croak.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        croak.AddComponent<CroakWeaponIK>(); // right hand holds the Needle when he's on the Player
        PrefabUtility.SaveAsPrefabAssetAndConnect(croak, PrefabPath, InteractionMode.AutomatedAction);

        // Test-scene-only extras: keyboard preview, a floor, and a camera looking at his face
        croak.AddComponent<CroakAnimPreview>();
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        var cam = Camera.main;
        cam.transform.position = new Vector3(0f, 1.6f, 4.5f);
        cam.transform.LookAt(new Vector3(0f, 1f, 0f));

        EditorSceneManager.SaveScene(scene, ScenePath);
        Selection.activeGameObject = croak;
        Debug.Log("Built " + ScenePath + ". Press Play: hold W to walk, A/D to turn, Space to stab.");
    }

    // Menu: MURP > Put Croak On Player
    // Opens the Main scene, adds the Croak prefab inside the Player object (as "CroakModel"),
    // and hides the old capsule. The Player keeps its collider, Rigidbody and scripts.
    [MenuItem("MURP/Put Croak On Player")]
    public static void PutOnPlayer()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogError("No Croak prefab yet. Run MURP > Build Croak Test Scene first.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
        var player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("Couldn't find an object named 'Player' in Main.unity.");
            return;
        }
        if (player.transform.Find("CroakModel") != null)
        {
            Debug.Log("Croak is already on the Player.");
            return;
        }

        var croak = (GameObject)PrefabUtility.InstantiatePrefab(prefab, player.transform);
        croak.name = "CroakModel";
        croak.transform.localPosition = new Vector3(0f, -1f, 0f); // capsule is 2 tall, so its bottom is 1 below center
        croak.transform.localRotation = Quaternion.identity;
        croak.transform.localScale = Vector3.one;

        var capsuleMesh = player.GetComponent<MeshRenderer>();
        if (capsuleMesh != null) capsuleMesh.enabled = false; // hide the capsule, keep its collider

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = croak;
        Debug.Log("Croak added to the Player in Main.unity.");
    }

    static AnimatorController BuildController(AnimationClip idle, AnimationClip walk, AnimationClip stab)
    {
        AssetDatabase.DeleteAsset(ControllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        // Same parameter names the player script will set later
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Stab", AnimatorControllerParameterType.Trigger);

        EnableIKPass(controller);

        var sm = controller.layers[0].stateMachine;
        var sIdle = sm.AddState("Idle", new Vector3(300, 0));
        var sWalk = sm.AddState("Walk", new Vector3(300, 120));
        var sStab = sm.AddState("Stab", new Vector3(560, 60));
        sIdle.motion = idle;
        sWalk.motion = walk;
        sStab.motion = stab;
        sStab.speed = StabSpeed;
        sm.defaultState = sIdle;

        Link(sIdle, sWalk, 0.15f).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Link(sWalk, sIdle, 0.15f).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        Link(sIdle, sStab, 0.1f).AddCondition(AnimatorConditionMode.If, 0f, "Stab");
        Link(sWalk, sStab, 0.1f).AddCondition(AnimatorConditionMode.If, 0f, "Stab");

        var back = sStab.AddTransition(sIdle);  // return to idle when the stab finishes
        back.hasExitTime = true;
        back.exitTime = 0.9f;
        back.duration = 0.15f;

        AssetDatabase.SaveAssets();
        return controller;
    }

    // Menu: MURP > Make Croak Hold The Needle
    // Adds CroakWeaponIK to the existing Croak prefab and turns on IK Pass in his controller,
    // without rebuilding anything else.
    [MenuItem("MURP/Make Croak Hold The Needle")]
    public static void HoldNeedle()
    {
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError("No Croak controller yet. Run MURP > Build Croak Test Scene first.");
            return;
        }
        EnableIKPass(controller);
        SetStateSpeed(controller, "Stab", StabSpeed);

        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            if (root.GetComponent<CroakWeaponIK>() == null) root.AddComponent<CroakWeaponIK>();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Croak now holds the Needle (IK on " + PrefabPath + ").");
    }

    // The Mixamo bayonet stab is ~3.3 s long; play it faster to match the quick needle jab.
    // To fine-tune later: Animator window > click the Stab state > Speed in the Inspector.
    const float StabSpeed = 1.5f;

    static void SetStateSpeed(AnimatorController controller, string stateName, float speed)
    {
        foreach (var child in controller.layers[0].stateMachine.states)
        {
            if (child.state.name == stateName)
            {
                child.state.speed = speed;
                EditorUtility.SetDirty(child.state);
            }
        }
    }

    static void EnableIKPass(AnimatorController controller)
    {
        var layers = controller.layers;  // layers is a copy; edit it and assign it back
        layers[0].iKPass = true;
        controller.layers = layers;
        EditorUtility.SetDirty(controller);
    }

    static AnimatorStateTransition Link(AnimatorState from, AnimatorState to, float blend)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = blend;
        return t;
    }

    static AnimationClip LoadClip(string name)
    {
        return AssetDatabase.LoadAllAssetsAtPath(Folder + "/Croak@" + name + ".fbx")
            .OfType<AnimationClip>()
            .FirstOrDefault(c => !c.name.StartsWith("__preview__"));
    }
}
