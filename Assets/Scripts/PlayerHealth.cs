using UnityEngine;
using UnityEngine.SceneManagement;

// Croak's stuffing (health). Separate from PlayerHandler.cs so that file stays untouched.
// Put this on the Player object, next to PlayerHandler.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    private int health;

    public int Health => health;        // read by StuffingMeter.cs
    public int MaxHealth => maxHealth;  // read by StuffingMeter.cs

    void Awake()
    {
        health = maxHealth; // start full
    }

    // Enemies call this when an attack lands (EnemyAI sends "TakeDamage" to the player)
    public void TakeDamage(int amount)
    {
        health = Mathf.Max(health - amount, 0);
        Debug.Log("Croak hit! Stuffing: " + health);

        if (health == 0)
        {
            // Out of stuffing: restart the level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
        Debug.Log("Patched up! Stuffing: " + health);
    }

    private GameObject lastPatchUsed; // stops one patch healing twice (Croak has several colliders)

    // When Croak touches a patch: heal once and remove the patch, as one action.
    void OnTriggerEnter(Collider other)
    {
        GameObject patch = FindPatch(other.transform);
        if (patch == null || patch == lastPatchUsed) return;

        lastPatchUsed = patch;
        Heal(1);
        Destroy(patch); // used up, so it can't heal again or stay on the ground
    }

    // The patch's collider might be on a child, so look up through its parents for the Patch script
    GameObject FindPatch(Transform t)
    {
        while (t != null)
        {
            if (t.GetComponent("Patch") != null) return t.gameObject;
            t = t.parent;
        }
        return null;
    }
}
