using UnityEngine;
using UnityEngine.SceneManagement;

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

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent("Patch") != null)
            Heal(1);
    }
}