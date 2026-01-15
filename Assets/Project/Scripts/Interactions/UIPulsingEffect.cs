using UnityEngine;

public class UIPulsingEffect : MonoBehaviour
{
    [Header("Settings")]
    public float pulseSpeed = 5f;
    public float pulseAmount = 0.1f; // How much it grows (0.1 = 10%)

    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;
    }

    void Update()
    {
        // Creates a smooth wave between -1 and 1
        float sineWave = Mathf.Sin(Time.time * pulseSpeed);
        
        // Calculate new scale based on the wave
        Vector3 newScale = initialScale * (1 + sineWave * pulseAmount);
        
        transform.localScale = newScale;
    }
}