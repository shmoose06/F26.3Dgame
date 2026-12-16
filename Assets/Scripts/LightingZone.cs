using System.Collections;
using UnityEngine;

// Changes the whole scene's lighting mood when Croak walks into this zone:
// ambient light, fog, and the directional light 
// Use one zone for outside (Shopping District) and one for inside (Theater + Stage).
public class LightingZone : MonoBehaviour
{
    [SerializeField] private bool applyOnStart = false;   // tick on the zone where the game starts

    [Header("Ambient and fog")]
    [SerializeField] private Color ambientColor = new Color(0.08f, 0.10f, 0.16f);
    [SerializeField] private Color fogColor = new Color(0.12f, 0.14f, 0.20f);
    [SerializeField] private float fogDensity = 0.035f;

    [Header("Directional light (moon)")]
    [SerializeField] private Light moon;
    [SerializeField] private Color moonColor = new Color(0.6f, 0.7f, 1f);
    [SerializeField] private float moonIntensity = 0.35f;

    [Header("Blend")]
    [SerializeField] private float blendTime = 1.5f; // seconds to fade from one mood to the other

    private static LightingZone current; // the zone whose lighting is active right now

    void Start()
    {
        if (applyOnStart)
        {
            current = this;
            ApplyInstantly();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerInventory>() == null) return;
        if (current == this) return;

        if (current != null) current.StopAllCoroutines(); // stop the other zone's fade
        current = this;
        StartCoroutine(Blend());
    }

    void ApplyInstantly()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
        if (moon != null)
        {
            moon.color = moonColor;
            moon.intensity = moonIntensity;
        }
    }

    IEnumerator Blend()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;

        Color startAmbient = RenderSettings.ambientLight;
        Color startFog = RenderSettings.fogColor;
        float startDensity = RenderSettings.fogDensity;
        Color startMoonColor = moon != null ? moon.color : Color.white;
        float startMoonIntensity = moon != null ? moon.intensity : 0f;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / blendTime;
            RenderSettings.ambientLight = Color.Lerp(startAmbient, ambientColor, t);
            RenderSettings.fogColor = Color.Lerp(startFog, fogColor, t);
            RenderSettings.fogDensity = Mathf.Lerp(startDensity, fogDensity, t);
            if (moon != null)
            {
                moon.color = Color.Lerp(startMoonColor, moonColor, t);
                moon.intensity = Mathf.Lerp(startMoonIntensity, moonIntensity, t);
            }
            yield return null;
        }
    }
}