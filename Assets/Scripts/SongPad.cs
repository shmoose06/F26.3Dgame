using System.Collections;
using UnityEngine;

// One floor pad for the theme song puzzle. Lights up when stepped on or when the tune plays.
// Needs a collider with "Is Trigger" ticked.
// A step only counts when Croak's CENTER is over the pad, so brushing a neighbouring
// pad with his edge doesn't count as a wrong note.
public class SongPad : MonoBehaviour
{
    [SerializeField] private float dimAmount = 0.7f;  // how dark the pad is when off (0 = full color, 1 = black)
    [SerializeField] private AudioSource sound;     // optional: a note that plays when the pad lights

    public System.Action<SongPad> OnStepped;         // the puzzle listens to this

    private Renderer rend;
    private Collider padCollider;
    private Color litColor;   // the pad's own material color
    private Color baseColor;  // a darker version of it, for "off"
    private bool playerOnPad; // true while Croak's center is over this pad

    void Awake()
    {
        rend = GetComponent<Renderer>();
        padCollider = GetComponent<Collider>();

        // Find this pad's Audio Source automatically if the Sound slot is empty,
        // and make sure it only plays when the script tells it to
        if (sound == null) sound = GetComponent<AudioSource>();
        if (sound != null)
        {
            sound.playOnAwake = false;
            sound.loop = false;
            sound.Stop();
        }

        // Use whatever color the pad's material already is (red, blue, green, yellow...)
        litColor = rend.material.color;
        baseColor = Color.Lerp(litColor, Color.black, dimAmount);
        rend.material.color = baseColor;
    }

    // Runs every physics step while something overlaps the pad
    void OnTriggerStay(Collider other)
    {
        PlayerInventory player = other.GetComponentInParent<PlayerInventory>();
        if (player == null) return;

        // Is the middle of Croak (not just his edge) over this pad?
        Vector3 p = player.transform.position;
        Bounds b = padCollider.bounds;
        bool centered = p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z;

        if (centered && !playerOnPad)
        {
            playerOnPad = true;
            OnStepped?.Invoke(this); // counts once, until he steps off again
        }
        else if (!centered)
        {
            playerOnPad = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() != null)
            playerOnPad = false;
    }

    // Turns the pad on or off and leaves it that way (used for correct steps)
    public void SetLit(bool on)
    {
        rend.material.color = on ? litColor : baseColor;
    }

    public void PlaySound()
    {
        if (sound != null) sound.Play();
    }

    public IEnumerator Flash(float duration)
    {
        rend.material.color = litColor;
        if (sound != null) sound.Play();
        yield return new WaitForSeconds(duration);
        rend.material.color = baseColor;
    }
}