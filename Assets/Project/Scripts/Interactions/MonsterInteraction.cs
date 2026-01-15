using UnityEngine;

public class MonsterInteraction : MonoBehaviour
{
    [Header("Setup")]
    public GameObject promptE; 
    public SpriteRenderer bodyRenderer; 
    
    // --- NEW: THE ANCHOR ---
    public Transform groundCheck; 

    [Header("Settings")]
    public int clicksToKill = 10; 
    public float shrinkAmount = 0.2f; 
    public float minSize = 0.1f;

    [Header("Pulse Settings")]
    public float pulseSpeed = 3.0f;     
    public float pulseStrength = 0.05f; 

    private bool isPlayerInRange = false;
    private Vector3 currentBaseScale;   

    private void Start()
    {
        currentBaseScale = transform.localScale;

        if (promptE != null) promptE.SetActive(false);
        if (bodyRenderer == null) bodyRenderer = GetComponentInChildren<SpriteRenderer>();

        // Safety check
        if (groundCheck == null) Debug.LogError("MonsterInteraction: Please drag the GroundCheck object into the script!");
    }

    private void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ShrinkMonster();
        }

        ApplyPulse();
    }

    void ApplyPulse()
    {
        float sineWave = Mathf.Sin(Time.time * pulseSpeed);
        float pulseOffset = sineWave * pulseStrength;
        transform.localScale = currentBaseScale + (Vector3.one * pulseOffset);
    }

   void ShrinkMonster()
    {
        if (groundCheck == null) return;

        // 1. ANCHOR: Remember exactly where the GroundCheck is in the world
        Vector3 anchorPosition = groundCheck.position;

        // 2. SHRINK
        currentBaseScale -= (Vector3.one * shrinkAmount);

        if (currentBaseScale.x <= minSize) 
        {
            Destroy(gameObject);
            return;
        }

        // Apply scale
        transform.localScale = currentBaseScale;

        // 3. SNAP BACK
        // After shrinking, the GroundCheck might have moved (drifted).
        // We calculate that drift and push the parent back to fix it.
        Vector3 newGroundCheckPos = groundCheck.position;
        Vector3 drift = anchorPosition - newGroundCheckPos;

        transform.position += drift;

        Debug.Log("Monster shrunk and snapped to GroundCheck!");
    }

    // --- DETECTION LOGIC ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (promptE != null) promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (promptE != null) promptE.SetActive(false);
        }
    }
}