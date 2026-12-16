using UnityEditor;

// Automatically applies the right import settings to Croak's Mixamo files
// (anything in Assets/Models/Characters/Croak/), so nobody has to set them by hand.
//  - Croak.fbx          -> Humanoid rig, the model used in the game
//  - Croak@<Name>.fbx   -> Humanoid animation clip named <Name>; Idle and Walk loop
public class CroakImportSettings : AssetPostprocessor
{
    const string Folder = "Assets/Models/Characters/Croak/";

    bool IsCroakFile => assetPath.StartsWith(Folder) && assetPath.EndsWith(".fbx");
    bool IsAnimationFile => assetPath.Contains("@");

    void OnPreprocessModel()
    {
        if (!IsCroakFile) return;
        var importer = (ModelImporter)assetImporter;

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;

        // Animation files carry a copy of the mesh; only the main model needs materials
        if (IsAnimationFile)
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
    }

    void OnPreprocessAnimation()
    {
        if (!IsCroakFile || !IsAnimationFile) return;
        var importer = (ModelImporter)assetImporter;

        // "Croak@Walk.fbx" -> "Walk"
        string clipName = assetPath.Substring(assetPath.LastIndexOf('@') + 1).Replace(".fbx", "");
        bool loops = clipName == "Idle" || clipName == "Walk";

        var clips = importer.defaultClipAnimations;
        foreach (var clip in clips)
        {
            clip.name = clipName;
            clip.loopTime = loops;
            // Keep the body in place; Croak's movement script does the actual moving
            clip.lockRootRotation = true;
            clip.lockRootHeightY = true;
            clip.lockRootPositionXZ = true;
            clip.keepOriginalOrientation = true;
            clip.keepOriginalPositionY = true;
            clip.keepOriginalPositionXZ = true;
        }
        importer.clipAnimations = clips;
    }
}
