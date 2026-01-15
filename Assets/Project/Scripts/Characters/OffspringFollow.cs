using UnityEngine;

public class OffspringFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public float smoothSpeed = 3f;
    public Vector3 offset = new Vector3(-2f, 0f, 0f); 
    
    private Transform target; 
    private Vector3? fixedTargetPos = null; // If this has a value, we go here instead of following player
    private bool isFollowing = false;

    public void Init(Transform playerTransform, Vector3 randomOffset)
    {
        target = playerTransform;
        offset += randomOffset; 
        isFollowing = true;
        fixedTargetPos = null;
    }

    // New function to switch behavior
    public void GoToFinalSpot(float xPosition)
    {
        // Stop following player
        target = null;
        
        // Set new fixed destination (maintain current Y/Z height, just change X)
        fixedTargetPos = new Vector3(xPosition, transform.position.y, transform.position.z);
    }

    void Update()
    {
        Vector3 targetPosition = transform.position;

        // 1. If we are following the Player
        if (target != null)
        {
            targetPosition = target.position + offset;
        }
        // 2. If we are ordered to go to a Fixed Spot (Retreat logic)
        else if (fixedTargetPos.HasValue)
        {
            // We use the fixed spot + the original offset so they maintain formation
            // (Remove '+ offset' if you want them to all pile up on the exact spot)
            targetPosition = fixedTargetPos.Value + new Vector3(offset.x, 0, 0);
        }

        if (isFollowing)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        }
    }
}