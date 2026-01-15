using UnityEngine;

public class AnimaisIdoso : MonoBehaviour
{
    [Header("UI Setup")]
    public GameObject promptE; 

    [Header("Follow Settings")]
    public float followSpeed = 4f;     
    public float stoppingDistance = 1.5f; // Personal space
    
    [Header("Stop Settings")]
    public float stopFollowXPosition = 660f; 

    // Internal State
    private Transform playerTarget;
    private bool isPlayerInRange = false;
    private bool isFollowing = false;
    private bool hasFinished = false; // Tracks if we reached the end limit

    void Start()
    {
        if (promptE != null) promptE.SetActive(false);
    }

    void Update()
    {
        // 1. CHECK FOR INPUT
        // (Only works if player is close, we aren't already following, and we haven't finished yet)
        if (isPlayerInRange && !isFollowing && !hasFinished && Input.GetKeyDown(KeyCode.E))
        {
            StartFollowing();
        }

        // 2. MOVEMENT LOGIC
        if (isFollowing && playerTarget != null)
        {
            // A. Check if we reached the absolute limit (660)
            if (transform.position.x >= stopFollowXPosition)
            {
                StopFollowing();
                return;
            }

            // B. Follow the player
            float distance = Vector3.Distance(transform.position, playerTarget.position);

            if (distance > stoppingDistance)
            {
                transform.position = Vector3.MoveTowards(transform.position, playerTarget.position, followSpeed * Time.deltaTime);
            }
        }
    }

    void StartFollowing()
    {
        isFollowing = true;
        if (promptE != null) promptE.SetActive(false);
        Debug.Log("AnimaisIdoso started following.");
    }

    void StopFollowing()
    {
        isFollowing = false;
        hasFinished = true; // Permanently stop this script from reacting again
        Debug.Log("AnimaisIdoso reached the limit (660) and stopped.");
    }

    // --- PHYSICS DETECTION ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isFollowing && !hasFinished)
        {
            isPlayerInRange = true;
            playerTarget = other.transform;
            if (promptE != null) promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (promptE != null) promptE.SetActive(false);
        }
    }
}