using UnityEngine;
using System.Collections;

public class ObjectAbsorption : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float absorbSpeed = 5f;

    public void StartAbsorption(GameObject targetPlayer)
    {
        // DEBUG 1: Check if the method is actually called
        Debug.Log($"StartAbsorption called on {gameObject.name}");

        if (targetPlayer == null)
        {
            // DEBUG 2: This is the most likely culprit
            Debug.LogError("StartAbsorption Failed: targetPlayer is NULL! Check LoveInteraction.");
            return;
        }

        StartCoroutine(AbsorbRoutine(targetPlayer));
    }

    private IEnumerator AbsorbRoutine(GameObject target)
    {
        // 1. Detach from the OvalFormation Parent
        transform.SetParent(null);

        // 2. Disable Physics
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // DEBUG 3: Confirm the routine has started
        Debug.Log("AbsorbRoutine started. Moving toward target.");

        while (target != null && Vector3.Distance(transform.position, target.transform.position) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, target.transform.position, absorbSpeed * Time.deltaTime);
            transform.localScale = Vector3.Lerp(transform.localScale, Vector3.zero, absorbSpeed * Time.deltaTime);
            
            yield return null; 
        }

        // 4. Finish
        Debug.Log("Object Absorbed and Destroyed");
        Destroy(gameObject);
    }
}