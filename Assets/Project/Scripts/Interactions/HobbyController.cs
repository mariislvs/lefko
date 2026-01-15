using UnityEngine;
using System.Collections;

public class HobbyController : MonoBehaviour
{
    [Header("Phase 1: Revelation")]
    public float targetScale = 1.5f; // How big it gets
    public float liftHeight = 1.5f;  // How high it goes
    public float growthDuration = 0.8f;

    [Header("Phase 2: Absorption")]
    public float absorbDuration = 0.6f;
    public Vector3 playerCenterOffset = new Vector3(0, 1.0f, 0); // Aim for chest, not feet

    private bool isAnimating = false;

    // We now require the Player to be passed in so we know where to fly
    public void ActivateHobby(GameObject player)
    {
        if (isAnimating) return;
        StartCoroutine(AbsorptionRoutine(player.transform));
    }

    IEnumerator AbsorptionRoutine(Transform player)
    {
        isAnimating = true;

        // --- PHASE 1: GROW & LIFT ---
        Vector3 startPos = transform.localPosition;
        Vector3 peakPos = startPos + new Vector3(0, liftHeight, 0);
        
        Vector3 startScale = transform.localScale;
        Vector3 peakScale = startScale * targetScale;

        float timer = 0f;
        while (timer < growthDuration)
        {
            timer += Time.deltaTime;
            float t = timer / growthDuration;
            // Ease Out Back (Overshoots slightly for a "pop" effect)
            float ease = t * t * (3f - 2f * t); 

            transform.localPosition = Vector3.Lerp(startPos, peakPos, ease);
            transform.localScale = Vector3.Lerp(startScale, peakScale, ease);

            yield return null;
        }

        // Brief pause to admire the item
        yield return new WaitForSeconds(0.2f);

        // --- PHASE 2: FLY TO PLAYER & SHRINK ---
        timer = 0f;
        
        // We need world position now because we might move away from the parent
        Vector3 flyStartPos = transform.position; 
        
        while (timer < absorbDuration)
        {
            timer += Time.deltaTime;
            float t = timer / absorbDuration;
            
            // Ease In (Starts slow, zooms in fast)
            float ease = t * t; 

            // 1. Move towards Player (Dynamic target in case player moves)
            Vector3 targetPos = player.position + playerCenterOffset;
            transform.position = Vector3.Lerp(flyStartPos, targetPos, ease);

            // 2. Shrink to Nothing
            transform.localScale = Vector3.Lerp(peakScale, Vector3.zero, ease);

            yield return null;
        }

        // --- PHASE 3: POOF ---
        Destroy(gameObject);
    }
}