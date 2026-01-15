using UnityEngine;

public class PhaseExitTrigger : MonoBehaviour
{
    public LevelGenerator generator; 
    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Log EVERYTHING that hits the trigger to check for tag issues
        // Debug.Log($"[Trigger] Something hit me: {other.gameObject.name} (Tag: {other.tag})");

        if (!hasTriggered && other.CompareTag("Player"))
        {
            Debug.Log($"[Trigger] SUCCESS! Player hit trigger at X: {transform.position.x}");
            hasTriggered = true;

            if (generator != null)
            {
                generator.OnPhaseExitTriggered(transform.position.x);
            }
            else
            {
                Debug.LogError("[Trigger] FAILED: Generator reference is missing!");
            }
        }
    }
}