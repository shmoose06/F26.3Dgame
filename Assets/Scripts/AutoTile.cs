using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class AutoTile : MonoBehaviour
{
    [SerializeField] private float tileSize = 2f; // one copy of the texture covers this many units

    void OnEnable() { Apply(); }
    void OnValidate() { Apply(); }

    void Update()
    {
        // In the editor, re-apply whenever the object is resized
        if (!Application.isPlaying && transform.hasChanged)
        {
            Apply();
            transform.hasChanged = false;
        }
    }

    void Apply()
    {
        Renderer r = GetComponent<Renderer>();
        if (r == null || tileSize <= 0f) return;

        Vector3 s = transform.lossyScale;
        float width, height;

        MeshFilter mf = GetComponent<MeshFilter>();
        bool isPlane = mf != null && mf.sharedMesh != null && mf.sharedMesh.name == "Plane";

        if (isPlane)
        {
            // Unity's Plane is 10x10 units at scale 1, and lies flat (x and z)
            width = s.x * 10f;
            height = s.z * 10f;
        }
        else
        {
            // Cubes: use the long side and the height (fits walls, seats, shops)
            width = Mathf.Max(s.x, s.z);
            height = s.y;
        }

        // A property block changes the tiling for THIS object only,
        // so many objects can share one material and each still tiles correctly
        MaterialPropertyBlock block = new MaterialPropertyBlock();
        r.GetPropertyBlock(block);
        block.SetVector("_BaseMap_ST", new Vector4(width / tileSize, height / tileSize, 0f, 0f));
        r.SetPropertyBlock(block);
    }
}
