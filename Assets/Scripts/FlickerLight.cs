using UnityEngine;

// Makes a light flicker like an old, failing bulb, with the odd short blackout.
// Put it on any Point Light or Spot Light.
[RequireComponent(typeof(Light))]
public class FlickerLight : MonoBehaviour
{
    [SerializeField] private float minBrightness = 0.6f;     // dimmest it gets (0.6 = 60% of normal)
    [SerializeField] private float flickerSpeed = 8f;        // higher = more nervous flicker
    [SerializeField] private float blackoutsPerSecond = 0.3f; // chance of a short blackout each second
    [SerializeField] private float blackoutLength = 0.12f;   // seconds

    private Light lt;
    private float baseIntensity;
    private float seed;
    private float blackoutUntil;

    void Awake()
    {
        lt = GetComponent<Light>();
        baseIntensity = lt.intensity;
        seed = Random.value * 100f; // each light flickers differently
    }

    void Update()
    {
        if (Time.time < blackoutUntil)
        {
            lt.intensity = 0f;
            return;
        }

        if (Random.value < blackoutsPerSecond * Time.deltaTime)
            blackoutUntil = Time.time + blackoutLength;

        // Perlin noise gives a smooth, natural-looking wobble instead of pure random jumps
        float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
        lt.intensity = baseIntensity * Mathf.Lerp(minBrightness, 1f, n);
    }
}
