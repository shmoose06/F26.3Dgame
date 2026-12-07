using UnityEngine;

// Lets the player's needle damage an enemy. The needle needs a trigger collider,
// the tag "PlayerWeapon", and the NeedleHitbox script (so only real stabs count).
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float hitCooldown = 0.3f; // one stab = one hit

    private int health;
    private float lastHitTime = -10f;

    void Awake()
    {
        health = maxHealth;
    }

    // "Stay" instead of "Enter": if the needle is already touching the enemy when
    // Croak stabs, the stab still counts.
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("PlayerWeapon")) return;

        NeedleHitbox needle = other.GetComponent<NeedleHitbox>();
        if (needle != null && !needle.IsStriking) return; // just touching, not stabbing

        TakeHit(1);
    }

    public void TakeHit(int amount)
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        health -= amount;
        Debug.Log(name + " hit! Health left: " + health);

        if (health <= 0)
            Destroy(gameObject);
    }
}