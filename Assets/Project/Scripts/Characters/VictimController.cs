using UnityEngine;
using System.Collections;

public class VictimController : MonoBehaviour
{
    [Header("Animation Settings")]
    public float moveDuration = 1.0f;
    public float liftHeight = 1.5f;
    public float closeDistance = 1.5f;
    public float waitTime = 0.5f;

    private Vector3 initialPos;
    private bool isAnimating = false;

    void Start()
    {
        initialPos = transform.position;
    }

    public void ActivateVictim(GameObject player)
    {
        if (isAnimating) return;
        StartCoroutine(VictimRoutine(player.transform));
    }

    IEnumerator VictimRoutine(Transform player)
    {
        isAnimating = true;

        // 1. Setup Physics (Stop player from falling)
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        bool wasSimulated = false;
        if (playerRb != null)
        {
            wasSimulated = playerRb.simulated;
            playerRb.simulated = false;
            playerRb.linearVelocity = Vector2.zero;
        }

        // 2. Calculate Center Point
        Vector3 center = (player.position + transform.position) / 2f;
        center.y += liftHeight; // Center point is in the air

        Vector3 playerStart = player.position;
        Vector3 victimStart = transform.position;

        // 3. Move Together & Up
        float timer = 0f;
        while (timer < moveDuration)
        {
            timer += Time.deltaTime;
            float t = timer / moveDuration;
            // Smooth ease
            t = t * t * (3f - 2f * t);

            // Victim moves to Left of center, Player to Right (or vice versa based on dist)
            // Simpler: Just Lerp towards the center
            
            // Move Victim
            Vector3 targetVictim = center + (Vector3.left * (closeDistance/2f));
            transform.position = Vector3.Lerp(victimStart, targetVictim, t);

            // Move Player
            Vector3 targetPlayer = center + (Vector3.right * (closeDistance/2f));
            player.position = Vector3.Lerp(playerStart, targetPlayer, t);

            yield return null;
        }

        // 4. Wait
        yield return new WaitForSeconds(waitTime);

        // 5. Split Back (Return to original spots)
        timer = 0f;
        Vector3 victimEndPos = transform.position;
        Vector3 playerEndPos = player.position;

        while (timer < moveDuration)
        {
            timer += Time.deltaTime;
            float t = timer / moveDuration;
            t = t * t * (3f - 2f * t);

            transform.position = Vector3.Lerp(victimEndPos, initialPos, t);
            
            // Player drops naturally via physics after this loop, 
            // but we can lerp X back so they aren't stuck in mid-air X position
            Vector3 playerReturn = playerStart;
            playerReturn.y = playerEndPos.y; // Keep Y height, let gravity fix it later
            player.position = Vector3.Lerp(playerEndPos, playerReturn, t);

            yield return null;
        }

        transform.position = initialPos;

        // 6. Restore Physics
        if (playerRb != null)
        {
            playerRb.simulated = wasSimulated;
        }

        isAnimating = false;
    }
}