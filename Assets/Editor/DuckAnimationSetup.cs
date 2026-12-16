using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu: MURP > Set Up Duck Animations
// - Moves the waddle clip into the Duck folder as Duck_Waddle and makes it loop smoothly
// - Creates Duck_Peck: a quick forward peck with the neck and head
// - Builds Duck.controller: Waddle all the time, Peck when EnemyAI sends "Attack"
// - Puts the Animator on the Duck prefab so every duck in every scene gets it
// - Cleans up: removes the Animator that was added to a single duck in Main, deletes the stray controllers
// Safe to run again: it rebuilds the peck clip and the controller each time.
public static class DuckAnimationSetup
{
    const string Folder = "Assets/Models/Characters/Duck";
    const string WaddlePath = Folder + "/Duck_Waddle.anim";
    const string PeckPath = Folder + "/Duck_Peck.anim";
    const string ControllerPath = Folder + "/Duck.controller";
    const string PrefabPath = "Assets/PreFabs/Duck.prefab";
    const string NeckPath = "Model/Body/Neck";
    const string HeadPath = "Model/Body/Neck/Head";

    [MenuItem("MURP/Set Up Duck Animations")]
    public static void SetUp()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // 1. Waddle: reuse the clip made in the Animation window
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(WaddlePath) == null)
        {
            const string oldPath = "Assets/DuckAnimation.anim";
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(oldPath) == null)
            {
                Debug.LogError("Couldn't find the waddle clip at " + oldPath + " or " + WaddlePath + ".");
                return;
            }
            string error = AssetDatabase.MoveAsset(oldPath, WaddlePath);
            if (!string.IsNullOrEmpty(error)) { Debug.LogError(error); return; }
        }
        var waddle = AssetDatabase.LoadAssetAtPath<AnimationClip>(WaddlePath);
        CloseLoop(waddle, 1f);
        SetLoop(waddle, true);

        // 2. Peck: rest -> snap forward -> short hold -> back
        var peck = AssetDatabase.LoadAssetAtPath<AnimationClip>(PeckPath);
        if (peck == null)
        {
            peck = new AnimationClip();
            AssetDatabase.CreateAsset(peck, PeckPath);
        }
        peck.ClearCurves();
        float[] times = { 0f, 0.08f, 0.15f, 0.35f };
        SetEulerX(peck, NeckPath, times, new[] { 0f, 55f, 55f, 0f });  // positive X tips the neck forward
        SetEulerX(peck, HeadPath, times, new[] { 0f, 20f, 20f, 0f });  // head tilts down into the peck
        SetLoop(peck, false);
        EditorUtility.SetDirty(peck);

        // 3. Controller
        AssetDatabase.DeleteAsset(ControllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        var sm = controller.layers[0].stateMachine;
        var sWaddle = sm.AddState("Waddle", new Vector3(300, 0));
        var sPeck = sm.AddState("Peck", new Vector3(300, 120));
        sWaddle.motion = waddle;
        sPeck.motion = peck;
        sm.defaultState = sWaddle;

        var toPeck = sWaddle.AddTransition(sPeck);
        toPeck.hasExitTime = false;
        toPeck.duration = 0.05f;
        toPeck.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

        var back = sPeck.AddTransition(sWaddle);
        back.hasExitTime = true;
        back.exitTime = 1f;
        back.duration = 0.1f;

        // 4. Animator on the Duck prefab
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var animator = root.GetComponent<Animator>();
            if (animator == null) animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;  // EnemyAI does the moving
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }

        // 5. Remove Animators that were added to individual objects in Main (the prefab has one now)
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Single);
        int removed = 0;
        foreach (var go in scene.GetRootGameObjects())
        {
            foreach (var a in go.GetComponentsInChildren<Animator>(true))
            {
                if (PrefabUtility.IsAddedComponentOverride(a))
                {
                    PrefabUtility.RevertAddedComponent(a, InteractionMode.AutomatedAction);
                    removed++;
                }
            }
        }
        if (removed > 0) EditorSceneManager.SaveScene(scene);

        // 6. Delete the stray controllers made while experimenting
        AssetDatabase.DeleteAsset("Assets/Duck.controller");
        AssetDatabase.DeleteAsset("Assets/Duck 1.controller");
        AssetDatabase.SaveAssets();

        Debug.Log("Duck animations set up: Waddle + Peck on " + PrefabPath + ". Removed " + removed + " extra Animator(s) from Main.");
    }

    // Adds a final key equal to the first one so a looping clip doesn't pop
    static void CloseLoop(AnimationClip clip, float end)
    {
        foreach (var binding in AnimationUtility.GetCurveBindings(clip))
        {
            var curve = AnimationUtility.GetEditorCurve(clip, binding);
            if (curve == null || curve.length == 0) continue;
            if (curve.keys[curve.length - 1].time < end - 0.001f)
            {
                curve.AddKey(end, curve.keys[0].value);
                AnimationUtility.SetEditorCurve(clip, binding, curve);
            }
        }
    }

    static void SetLoop(AnimationClip clip, bool loop)
    {
        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
    }

    // Rotation curves need all three axes; Y and Z stay at 0
    static void SetEulerX(AnimationClip clip, string path, float[] times, float[] xValues)
    {
        var x = new AnimationCurve();
        var y = new AnimationCurve();
        var z = new AnimationCurve();
        for (int i = 0; i < times.Length; i++)
        {
            x.AddKey(times[i], xValues[i]);
            y.AddKey(times[i], 0f);
            z.AddKey(times[i], 0f);
        }
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "localEulerAnglesRaw.x"), x);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "localEulerAnglesRaw.y"), y);
        AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(path, typeof(Transform), "localEulerAnglesRaw.z"), z);
    }
}
