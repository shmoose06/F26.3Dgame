using UnityEngine;

// Lets the player's needle damage an enemy. 
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float hitCooldown = 0.3f; // stops one jab from counting multiple times

    private int health;
    private float lastHitTime = -10f;

    void Awake()
    {
        health = maxHealth;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerWeapon"))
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