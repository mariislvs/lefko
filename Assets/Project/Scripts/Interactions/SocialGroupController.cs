using UnityEngine;
using System.Collections;

public class SocialGroupController : MonoBehaviour
{
    [Header("Phase 1: Happy Jump")]
    public float jumpHeight = 1.0f;
    public float jumpDuration = 0.5f;

    [Header("Phase 2: Movement Settings")]
    public float forwardStep = 12f;      // Step off platform
    public float groundY = -13.5f;       // Floor level
    public float waitXPosition = 400f;   // Where they wait for you
    public float finalXPosition = 450f;  // Where they exit to
    public float moveSpeed = 8f;

    private bool isActivated = false;

    // CHANGED: Now requires the player object so we can track their position
    public void ActivateGroup(GameObject player)
    {
        if (isActivated) return;
        StartCoroutine(SocialRoutine(player.transform));
    }

    IEnumerator SocialRoutine(Transform player)
    {
        isActivated = true;

        // --- PHASE 1: JUMP ---
        Vector3 startPos = transform.position;
        float timer = 0f;
        while (timer < jumpDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / jumpDuration;
            float yOffset = Mathf.Sin(progress * Mathf.PI) * jumpHeight;
            transform.position = new Vector3(startPos.x, startPos.y + yOffset, startPos.z);
            yield return null;
        }
        transform.position = startPos;
        yield return new WaitForSeconds(0.2f);

        // --- PHASE 2: DROP TO GROUND ---
        // 1. Walk off ledge
        Vector3 ledgeTarget = new Vector3(transform.position.x + forwardStep, transform.position.y, transform.position.z);
        yield return StartCoroutine(MoveToPoint(ledgeTarget));

        // 2. Drop down
        Vector3 groundTarget = new Vector3(transform.position.x, groundY, transform.position.z);
        yield return StartCoroutine(MoveToPoint(groundTarget));

        // --- PHASE 3: RUN TO WAIT POINT (X=400) ---
        Vector3 waitTarget = new Vector3(waitXPosition, groundY, transform.position.z);
        yield return StartCoroutine(MoveToPoint(waitTarget));

        // --- PHASE 4: WAIT FOR PLAYER ---
        // While the player is still to the left of us (less than 400), we wait.
        while (player.position.x < waitXPosition)
        {
            // Optional: You could play an Idle animation here
            yield return null; 
        }

        // --- PHASE 5: EXIT TOGETHER (X=450) ---
        Vector3 finalTarget = new Vector3(finalXPosition, groundY, transform.position.z);
        yield return StartCoroutine(MoveToPoint(finalTarget));
    }

    IEnumerator MoveToPoint(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
    }
}