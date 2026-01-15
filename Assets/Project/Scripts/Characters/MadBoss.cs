using UnityEngine;
using System.Collections; // Required for Coroutines

public class MadBoss : MonoBehaviour
{
    [Header("Timing")]
    public float rageDuration = 2.0f; // How long the anger lasts in seconds

    [Header("Madness Settings")]
    public float shakeSpeed = 50f;     
    public float shakeHeight = 0.1f;   

    [Header("Pulse Settings")]
    public float pulseSpeed = 30f;     
    public float pulseStrength = 0.1f; 

    // Internal state
    private Vector3 initialPosition;
    private Vector3 initialScale;
    private bool isRaging = false; // To prevent double-triggering while already mad

    void Start()
    {
        // Remember baseline
        initialPosition = transform.position;
        initialScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check for Player
        // 2. Check if we are currently calm (don't restart if already raging)
        if (other.CompareTag("Player") && !isRaging)
        {
            StartCoroutine(PerformRage());
        }
    }

    // This loop runs independently of the Update() loop
    IEnumerator PerformRage()
    {
        isRaging = true;
        float timer = 0f;

        // Update start position just in case the object moved/drifted before this interaction
        initialPosition = transform.position;

        while (timer < rageDuration)
        {
            // --- APPLY MADNESS ---
            
            // 1. Shake Y
            float yOffset = Mathf.Sin(Time.time * shakeSpeed) * shakeHeight;
            transform.position = initialPosition + new Vector3(0, yOffset, 0);

            // 2. Pulse Scale
            float scaleOffset = Mathf.Sin(Time.time * pulseSpeed) * pulseStrength;
            transform.localScale = initialScale + (Vector3.one * scaleOffset);

            // Wait for the next frame
            timer += Time.deltaTime;
            yield return null; 
        }

        // --- RESET ---
        // Snap back to perfect original position/size when time is up
        transform.position = initialPosition;
        transform.localScale = initialScale;
        
        isRaging = false;
    }
}