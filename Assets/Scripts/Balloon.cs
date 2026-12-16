using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Croak stabs it with the needle, dropping a health patch.
public class Balloon : MonoBehaviour
{
    [Header("Swelling")]
    [SerializeField] private float swellAmount = 0.15f; 
    [SerializeField] private float swellSpeed = 1.5f;
    [SerializeField] private float bobHeight = 0.15f;   // floats up and down this much
    [SerializeField] private float bobSpeed = 1f;

    [Header("Popping")]
    [SerializeField] private int hitsToPop = 1;
    [SerializeField] private GameObject patchPrefab;     
    [SerializeField] private float patchDropHeight = 0.5f;
    [SerializeField] private AudioClip popSound;         // optional
    [SerializeField] private float popVolume = 1f;

    [Header("When popped")]
    [SerializeField] private UnityEvent onPopped; 

    private Vector3 baseScale;
    private Vector3 basePosition;
    private float timeOffset;  // so several balloons don't all swell in sync
    private int hits;
    private bool popped;
    private float lastHitTime = -10f;

    void Awake()
    {
        baseScale = transform.localScale;
        basePosition = transform.position;
        timeOffset = Random.Range(0f, 10f);
    }

    void Update()
    {
        if (popped) return;

        float t = Time.time + timeOffset;
        float swell = 1f + swellAmount * (0.5f + 0.5f * Mathf.Sin(t * swellSpeed));
        transform.localScale = baseScale * swell;
        transform.position = basePosition + Vector3.up * Mathf.Sin(t * bobSpeed) * bobHeight;
    }

    void OnTriggerEnter(Collider other) { TryHit(other); }
    void OnTriggerStay(Collider other) { TryHit(other); }

    void TryHit(Collider other)
    {
        if (popped || !other.CompareTag("PlayerWeapon")) return;

        // Only a real stab counts, not bumping the needle into it
        NeedleHitbox needle = other.GetComponent<NeedleHitbox>();
        if (needle != null && !needle.IsStriking) return;

        if (Time.time - lastHitTime < 0.3f) return; // one stab = one hit
        lastHitTime = Time.time;

        hits++;
        if (hits >= hitsToPop)
            StartCoroutine(Pop());
    }

    IEnumerator Pop()
    {
        popped = true;

        // PlayClipAtPoint keeps playing even after this object is destroyed
        if (popSound != null)
            AudioSource.PlayClipAtPoint(popSound, transform.position, popVolume);

        // Quick "burst": puff up for a split second, then vanish
        Vector3 start = transform.localScale;
        float duration = 0.08f, elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = start * (1f + 0.4f * (elapsed / duration));
            yield return null;
        }

        if (patchPrefab != null)
        {
            Vector3 drop = transform.position;
            drop.y = patchDropHeight;
            Instantiate(patchPrefab, drop, Quaternion.identity);
            MessageUI.Show("POP! Something fell out...");
        }
        else
        {
            MessageUI.Show("POP!");
            Debug.LogWarning(name + ": popped, but its Patch Prefab slot is empty, so nothing dropped.");
        }
        onPopped.Invoke(); // run whatever is hooked up in the Inspector
        Destroy(gameObject);
    }
}