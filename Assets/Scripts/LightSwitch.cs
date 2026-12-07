using UnityEngine;

// A switch on the light board. The player stands near it and presses E to flip it.
// Needs a collider with "Is Trigger" ticked (the area where the player can reach it).
public class LightSwitch : MonoBehaviour
{
    [SerializeField] private Light linkedLight;   // the spotlight this switch turns on/off
    [SerializeField] private Renderer indicator;  // the switch's body; turns green (on) / red (off)
    [SerializeField] private bool isOn = false;

    public bool IsOn => isOn;
    public bool Locked { get; set; }               // the puzzle locks switches once it's solved
    public System.Action OnToggled;                 // the puzzle listens to this

    private int playerPartsInside; // counts player colliders in range (the player can have several)

    void Start()
    {
        Apply();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() == null) return;
        playerPartsInside++;
        if (!Locked) MessageUI.Show("Press E to flip the switch");
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() == null) return;
        playerPartsInside = Mathf.Max(0, playerPartsInside - 1);
    }

    void Update()
    {
        if (Locked || playerPartsInside == 0) return;
        if (Input.GetKeyDown(KeyCode.E)) // same input style as PlayerHandler
        {
            isOn = !isOn;
            Apply();
            OnToggled?.Invoke();
        }
    }

    void Apply()
    {
        if (linkedLight != null) linkedLight.enabled = isOn;
        if (indicator != null) indicator.material.color = isOn ? Color.green : Color.red;
    }
}