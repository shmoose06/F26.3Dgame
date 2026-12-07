using UnityEngine;
using UnityEngine.UI;

// The health bar ("stuffing meter"). Reads the player's health every frame.
// Reads from PlayerHealth.cs on the Player.
public class StuffingMeter : MonoBehaviour
{
    [SerializeField] private PlayerHealth player;
    [SerializeField] private Slider slider;
    [SerializeField] private Image fill;                                   // the slider's Fill image
    [SerializeField] private Color fullColor = new Color(0.95f, 0.9f, 0.75f); // stuffing cream
    [SerializeField] private Color emptyColor = new Color(0.8f, 0.15f, 0.15f);

    void Start()
    {
        slider.minValue = 0;
        slider.maxValue = player.MaxHealth;
        slider.interactable = false; // the player can't drag it with the mouse
    }

    void Update()
    {
        if (player == null) return;

        slider.value = player.Health;
        if (fill != null)
            fill.color = Color.Lerp(emptyColor, fullColor, (float)player.Health / player.MaxHealth);
    }
}
