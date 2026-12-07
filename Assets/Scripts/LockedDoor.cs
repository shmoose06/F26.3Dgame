using System.Collections;
using UnityEngine;

// A door that slides up when the player walks up to it holding the right key.
// Needs TWO Box Colliders: one solid (blocks the player) and one bigger with "Is Trigger" ticked.
public class LockedDoor : MonoBehaviour
{
    [SerializeField] private string requiredKeyId = "Lobby Key"; // must match the KeyPickup's Key Id exactly
    [SerializeField] private float openHeight = 3.5f;            // how far up it slides
    [SerializeField] private float openSpeed = 2f;

    private bool isOpen;

    void OnTriggerEnter(Collider other)
    {
        if (isOpen) return;

        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;

        if (inventory.HasKey(requiredKeyId))
        {
            MessageUI.Show("Unlocked with the " + requiredKeyId + ".");
            StartCoroutine(Open());
        }
        else
        {
            MessageUI.Show("It's locked. Maybe a key is somewhere nearby...");
        }
    }

    IEnumerator Open()
    {
        isOpen = true;
        Vector3 target = transform.position + Vector3.up * openHeight;
        while ((transform.position - target).sqrMagnitude > 0.0001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, openSpeed * Time.deltaTime);
            yield return null; // wait one frame, then keep moving
        }
    }
}