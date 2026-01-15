using UnityEngine;

public class PulseEffect : MonoBehaviour
{
    [Header("Settings")]
    public float pulseSpeed = 3.0f;     // How fast it breathes
    public float pulseStrength = 0.05f; // How much it expands/contracts

    private Vector3 initialScale;

    void Start()
    {
        // Remember the object's starting size so we pulse relative to it
        initialScale = transform.localScale;
    }

    void Update()
    {
        // 1. Calculate a smooth wave (-1 to 1) based on time
        float sineWave = Mathf.Sin(Time.time * pulseSpeed);

        // 2. Calculate the change in size
        float scaleOffset = sineWave * pulseStrength;

        // 3. Apply the new scale (Original Size + Breathing Amount)
        transform.localScale = initialScale + (Vector3.one * scaleOffset);
    }
}
