using UnityEngine;
using System.Collections;

public class PetController : MonoBehaviour
{
    [Header("References")]
    public Transform player; // Can be assigned automatically now

    [Header("State 1: Patrol (Idle)")]
    public float patrolSpeed = 2f;
    public float patrolDistance = 3f;
    
    [Header("State 2: Interaction (Excited Jumps)")]
    public int numberOfSmallJumps = 3;
    public float smallJumpHeight = 1.5f; 
    public float smallJumpDuration = 0.3f;

    [Header("State 3: Mounting (Twirl & Shoulder)")]
    public Vector3 shoulderOffset = new Vector3(-0.5f, 0.8f, 0); 
    public float mountJumpHeight = 3f;
    public float mountDuration = 1.0f;
    public float twirlSpeed = 720f; 

    [Header("State 4: Leaving (Auto-Trigger)")]
    public float leaveXPosition = 210f; 
    public float detachJumpDistance = 3f; 
    public float detachJumpHeight = 2f;

    // Internal State
    private bool isInteracting = false;
    private bool isOnShoulder = false;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // 1. PATROL (Only if not doing anything else)
        if (!isInteracting && !isOnShoulder)
        {
            HandlePatrol();
        }

        // 2. AUTO-LEAVE TRIGGER (Player reaches X=210)
        // Only run this check if we are currently riding the player
        if (isOnShoulder && player != null)
        {
            if (player.position.x >= leaveXPosition)
            {
                LeavePlayer();
            }
        }
    }

    // --- PUBLIC TRIGGER ---
    // This is called by InteractableObject.cs when E is pressed
    public void ActivatePetMovement(GameObject playerObj)
    {
        if (isInteracting || isOnShoulder) return;

        player = playerObj.transform; // Auto-assign the player
        StartCoroutine(InteractionRoutine());
    }

    // --- LOGIC: MOVEMENT ---

    void HandlePatrol()
    {
        // PingPong creates a value that bounces between 0 and patrolDistance
        float offset = Mathf.PingPong(Time.time * patrolSpeed, patrolDistance);
        // Center the patrol around the start position
        float xPos = startPos.x + offset - (patrolDistance / 2f);
        transform.position = new Vector3(xPos, transform.position.y, transform.position.z);
    }

    // --- LOGIC: THE INTERACTION SEQUENCE ---

    IEnumerator InteractionRoutine()
    {
        isInteracting = true;

        // PHASE 1: Small "Excited" Jumps
        for (int i = 0; i < numberOfSmallJumps; i++)
        {
            // Jump up and land at the same spot
            yield return StartCoroutine(JumpRoutine(transform.position, transform.position, smallJumpHeight, smallJumpDuration));
        }

        // PHASE 2: Big Jump + Twirl to Shoulder
        float timer = 0f;
        Vector3 jumpStartPos = transform.position;
        
        while (timer < mountDuration)
        {
            if (player == null) yield break; // Safety check

            timer += Time.deltaTime;
            float progress = timer / mountDuration;

            Vector3 targetPos = player.TransformPoint(shoulderOffset); 
            Vector3 currentPos = Vector3.Lerp(jumpStartPos, targetPos, progress);
            
            // Add arc height
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * mountJumpHeight;
            transform.position = currentPos;

            // Spin
            transform.Rotate(0, 0, twirlSpeed * Time.deltaTime);

            yield return null;
        }

        // PHASE 3: Snap to Shoulder
        if (player != null)
        {
            transform.SetParent(player); 
            transform.localPosition = shoulderOffset; 
            transform.rotation = Quaternion.identity; 
            isOnShoulder = true;
        }
        
        isInteracting = false;
    }

    IEnumerator JumpRoutine(Vector3 start, Vector3 end, float height, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;

            Vector3 pos = Vector3.Lerp(start, end, progress);
            // Parabola math for jump arc
            pos.y += 4 * height * progress * (1 - progress); 
            transform.position = pos;

            yield return null;
        }
        transform.position = end;
    }

    // --- PUBLIC METHOD: END OF INFANCIA ---
    public void LeavePlayer()
    {
        if (!isOnShoulder) return; 
        StartCoroutine(LeaveRoutine());
    }

    IEnumerator LeaveRoutine()
    {
        isOnShoulder = false; 
        isInteracting = true; // Lock patrol

        transform.SetParent(null);

        Vector3 landSpot = transform.position + (Vector3.left * detachJumpDistance);
        landSpot.y = startPos.y; 

        float timer = 0f;
        Vector3 startJumpPos = transform.position;
        float duration = 1.0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float progress = timer / duration;

            Vector3 currentPos = Vector3.Lerp(startJumpPos, landSpot, progress);
            currentPos.y += Mathf.Sin(progress * Mathf.PI) * detachJumpHeight;
            transform.position = currentPos;

            transform.Rotate(0, 0, -twirlSpeed * Time.deltaTime); 

            yield return null;
        }

        transform.position = landSpot;
        transform.rotation = Quaternion.identity;
    }
}