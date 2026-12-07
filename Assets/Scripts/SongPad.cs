using System.Collections;
using UnityEngine;

// One floor pad for the theme song puzzle. Lights up when stepped on or when the tune plays.
public class SongPad : MonoBehaviour
{
    [SerializeField] private Color baseColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color litColor = Color.yellow;
    [SerializeField] private AudioSource sound;     // optional: a note that plays when the pad lights

    public System.Action<SongPad> OnStepped;         // the puzzle listens to this

    private Renderer rend;
    private float lastStepTime = -10f;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = baseColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() == null) return;
        if (Time.time - lastStepTime < 0.4f) return; // ignore double hits from several player colliders
        lastStepTime = Time.time;
        OnStepped?.Invoke(this);
    }

    public IEnumerator Flash(float duration)
    {
        rend.material.color = litColor;
        if (sound != null) sound.Play();
        yield return new WaitForSeconds(duration);
        rend.material.color = baseColor;
    }
}