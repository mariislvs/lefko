using UnityEngine;
using System.Collections;

public class SubstanceController : MonoBehaviour
{
    [Header("Jiggers Settings")]
    public float shakeDuration = 2.0f;
    public float shakeIntensity = 0.1f; 

    [Header("Who else gets the jiggers?")]
    public GameObject[] affectedFriends; // Ensure the PARENT groups are here

    [Header("The Second Chance")]
    public RedeemableFriend[] possibleFriends; 
    
    [Header("Activation Condition")]
    public float activationX = 450f; // The X position friends must reach

    private bool isActivated = false;
    private InteractableObject myInteractable;
    private bool isReadyToInteract = false;

    void Start()
    {
        myInteractable = GetComponent<InteractableObject>();
        
        // FIX 2: Lock the substance immediately so player can't take it yet
        if (myInteractable != null)
        {
            myInteractable.ForceLock();
        }
    }

    void Update()
    {
        // FIX 2: If we aren't ready yet, check if friends have arrived
        if (!isReadyToInteract && !isActivated)
        {
            CheckIfFriendsArrived();
        }
    }

    void CheckIfFriendsArrived()
    {
        foreach (GameObject group in affectedFriends)
        {
            // We check if the group is active AND close enough to x=450
            if (group != null && group.activeInHierarchy)
            {
                // Check distance on X axis only
                if (Mathf.Abs(group.transform.position.x - activationX) < 1.0f)
                {
                    // They have arrived! Unlock the substance.
                    isReadyToInteract = true;
                    if (myInteractable != null)
                    {
                        myInteractable.Unlock();
                    }
                }
            }
        }
    }

    public void ActivateSubstance(GameObject player)
    {
        if (isActivated) return;
        isActivated = true;

        StartCoroutine(ShakeRoutine(player.transform, true));

        foreach (GameObject friendGroup in affectedFriends)
        {
            if (friendGroup != null && friendGroup.activeInHierarchy)
            {
                StartCoroutine(ShakeRoutine(friendGroup.transform, false));
            }
        }
    }
    
    // ... (Keep ShakeRoutine and TriggerActiveFriends unchanged below) ...
    
    IEnumerator ShakeRoutine(Transform target, bool isPlayer)
    {
        Vector3 originalLocalPos = target.localPosition;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;
            float x = Random.Range(-1f, 1f) * shakeIntensity;
            float y = Random.Range(-1f, 1f) * shakeIntensity;
            target.localPosition = originalLocalPos + new Vector3(x, y, 0);
            yield return null;
        }

        target.localPosition = originalLocalPos;

        if (isPlayer) 
        {
            TriggerActiveFriends();
        }
    }

void TriggerActiveFriends()
    {
        // loop through the lists by Index number (0, 1, etc.)
        for (int i = 0; i < affectedFriends.Length; i++)
        {
            // Safety check: make sure we don't go out of bounds if lists are different sizes
            if (i >= possibleFriends.Length) continue;

            // 1. Look at the GROUP (affectedFriends). Is it currently active?
            if (affectedFriends[i] != null && affectedFriends[i].activeInHierarchy)
            {
                // 2. If Yes, pick the FRIEND in the matching row (possibleFriends)
                if (possibleFriends[i] != null)
                {
                    Debug.Log($"Group {affectedFriends[i].name} is active. Moving {possibleFriends[i].name}.");
                    possibleFriends[i].GoToRedemptionSpot();
                }
            }
        }
    }
}