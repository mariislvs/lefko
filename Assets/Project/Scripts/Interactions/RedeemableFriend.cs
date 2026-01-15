using UnityEngine;
using System.Collections;

public class RedeemableFriend : MonoBehaviour
{
    [Header("Phase 1: Return to Redemption")]
    public float targetX = 430f;
    public float moveSpeed = 5f;

    [Header("Phase 2: The Hug")]
    public float liftHeight = 1.5f;
    public float closeDistance = 1.0f;
    public float hugDuration = 1.0f;

    private InteractableObject myInteractable;
    private bool isRedeeming = false;

    void Awake()
    {
        myInteractable = GetComponent<InteractableObject>();
        
        // FIX 1: Use ForceLock instead of disabling the component.
        // This guarantees the 'E' prompt and the collider logic are suppressed.
        if (myInteractable != null) 
        {
            myInteractable.ForceLock(); 
        }
    }

    public void GoToRedemptionSpot()
    {
        transform.SetParent(null);
        
        // Safety resets (as discussed previously)
        transform.rotation = Quaternion.identity; 
        transform.localScale = new Vector3(1, 1, 1); 
        Vector3 fixPos = transform.position;
        fixPos.z = -1f; 
        transform.position = fixPos;

        StartCoroutine(MoveToSpotRoutine());
    }

    IEnumerator MoveToSpotRoutine()
    {
        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);

        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPos;

        // FIX 1: Now that we have arrived, Unlock the interaction
        if (myInteractable != null) 
        {
            myInteractable.Unlock();
        }
    }

    // ... (Keep ActivateHug and HugRoutine below unchanged) ...
    public void ActivateHug(GameObject player)
    {
        if (isRedeeming) return;
        StartCoroutine(HugRoutine(player.transform));
    }

    IEnumerator HugRoutine(Transform player)
    {
        isRedeeming = true;
        Vector3 friendStart = transform.position;
        Vector3 playerStart = player.position;
        Vector3 center = (player.position + transform.position) / 2f;
        center.y += liftHeight; 

        float timer = 0f;
        while (timer < hugDuration)
        {
            timer += Time.deltaTime;
            float t = timer / hugDuration;
            t = t * t * (3f - 2f * t); 
            Vector3 targetFriend = center + (Vector3.left * (closeDistance / 2f));
            transform.position = Vector3.Lerp(friendStart, targetFriend, t);
            Vector3 targetPlayer = center + (Vector3.right * (closeDistance / 2f));
            player.position = Vector3.Lerp(playerStart, targetPlayer, t);
            yield return null;
        }
        yield return new WaitForSeconds(0.5f);
        timer = 0f;
        Vector3 friendEndPos = transform.position;
        Vector3 playerEndPos = player.position;
        while (timer < 0.5f)
        {
            timer += Time.deltaTime;
            float t = timer / 0.5f;
            transform.position = Vector3.Lerp(friendEndPos, friendStart, t);
            player.position = Vector3.Lerp(playerEndPos, playerStart, t);
            yield return null;
        }
    }
}