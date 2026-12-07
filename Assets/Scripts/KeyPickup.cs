using UnityEngine;

// A key the player collects by walking into it.
// Needs a collider with "Is Trigger" ticked.
public class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "Lobby Key"; // must match the door's Required Key Id exactly
    [SerializeField] private float spinSpeed = 90f;      // degrees per second, so it catches the eye

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        // GetComponentInParent finds the inventory even if we touched a child part of the player
        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;

        inventory.AddKey(keyId);
        Destroy(gameObject);
    }
}