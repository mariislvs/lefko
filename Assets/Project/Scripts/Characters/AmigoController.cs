using UnityEngine;
using System.Collections;

public class AmigoController : MonoBehaviour
{
    [Header("References")]
    public Transform player; // Assigned automatically

    [Header("Yin Yang Settings")]
    public float spinDuration = 2.5f; 
    public float spinSpeed = 360f;    
    public bool spiralIn = true;      
    public float finalDistance = 1.0f;

    [Header("Return Settings")]
    public float returnDuration = 0.5f; // Time to float back to start
    
    // State
    private bool isInteracting = false;
    private Vector3 initialPosition; 

    void Start()
    {
        initialPosition = transform.position;
    }

    public void ActivateAmigoSpin(GameObject playerObj)
    {
        if (isInteracting) return;

        player = playerObj.transform;
        StartCoroutine(YinYangSpinRoutine());
    }

    IEnumerator YinYangSpinRoutine()
    {
        isInteracting = true;

        // 1. SETUP: Prepare Physics
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        bool wasSimulated = false;

        if (playerRb != null) 
        {
            wasSimulated = playerRb.simulated;
            playerRb.simulated = false;
            playerRb.linearVelocity = Vector2.zero; 
        }

        // 2. CALCULATE GEOMETRY
        Vector3 centerPoint = (player.position + transform.position) / 2f;
        float currentDistance = Vector3.Distance(player.position, transform.position);
        float radius = currentDistance / 2f;

        Vector3 diff = player.position - centerPoint;
        float currentAngle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;

        // 3. EXECUTE SPIN
        float timer = 0f;
        while (timer < spinDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / spinDuration;

            // Spiral logic
            float activeRadius = radius;
            if (spiralIn)
            {
                activeRadius = Mathf.Lerp(radius, finalDistance / 2f, progress);
            }

            // Spin logic
            currentAngle += spinSpeed * Time.deltaTime;

            // Move Player
            float rad = currentAngle * Mathf.Deg2Rad;
            player.position = new Vector3(
                centerPoint.x + Mathf.Cos(rad) * activeRadius,
                centerPoint.y + Mathf.Sin(rad) * activeRadius,
                player.position.z
            );

            // Move Friend
            float friendRad = (currentAngle + 180f) * Mathf.Deg2Rad;
            transform.position = new Vector3(
                centerPoint.x + Mathf.Cos(friendRad) * activeRadius,
                centerPoint.y + Mathf.Sin(friendRad) * activeRadius,
                transform.position.z
            );

            yield return null;
        }

        // 4. DROP PLAYER FIRST
        // We re-enable physics immediately so the player starts falling
        // while the friend moves back to position.
        if (playerRb != null)
        {
            playerRb.simulated = wasSimulated;
        }

        // 5. SMOOTH RETURN TO START (The Fix)
        float returnTimer = 0f;
        Vector3 whereSpinEnded = transform.position;

        while (returnTimer < returnDuration)
        {
            returnTimer += Time.deltaTime;
            float t = returnTimer / returnDuration;

            // SmoothStep makes the movement start and end slowly (Ease In/Out)
            // It looks much more natural than a linear move
            t = t * t * (3f - 2f * t); 

            transform.position = Vector3.Lerp(whereSpinEnded, initialPosition, t);
            yield return null;
        }
        
        // Ensure exact position at the very end
        transform.position = initialPosition;
        
        isInteracting = false; 
    }
}