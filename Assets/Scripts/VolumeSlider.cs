using TMPro;
using UnityEngine;
using UnityEngine.UI;

// AudioListener.volume scales EVERY sound in the game (0 = silent, 1 = full).
// The setting is saved, so it's remembered next time the game starts.
[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    [SerializeField] private TMP_Text label;            // optional: shows "Volume 80%"
    [SerializeField] private float defaultVolume = 1f;  // used the very first time

    private const string SaveKey = "MasterVolume";
    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;

        // Load the saved volume (or the default the first time) and apply it
        float saved = PlayerPrefs.GetFloat(SaveKey, defaultVolume);
        slider.SetValueWithoutNotify(saved);
        Apply(saved);

        // Whenever the player drags the slider, run OnChanged
        slider.onValueChanged.AddListener(OnChanged);
    }

    void OnChanged(float value)
    {
        Apply(value);
        PlayerPrefs.SetFloat(SaveKey, value); // remember it for next time
    }

    void Apply(float value)
    {
        AudioListener.volume = value;
        if (label != null)
            label.text = "Volume " + Mathf.RoundToInt(value * 100f) + "%";
    }
}