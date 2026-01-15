using UnityEngine;
using UnityEngine.UI; // Needed for UI Images
using System;
using System.Collections;

public class ParentsMovement : MonoBehaviour 
{
    public event EventHandler OnParentReachedFinalPosition;
    public event Action OnStopMotionFinished;

    [Header("References")]
    public PlayerMovement playerScript;
    public SpriteRenderer parentSprite; // The in-game sprite

    [Header("Stage 1-3 Settings")]
    public float initialSpeed = 3f;
    public float initialStopX = 29f; 
    public float sprintTriggerX = 400f; 
    public float sprintSpeed = 50f;     
    public float sprintTargetX = 400f;  
    public float meetingPointX = 420f;  
    public float approachSpeed = 3f;    

    [Header("Stage 4: Canon Ascension")]
    public float canonTriggerX = 740f;    
    public float canonTargetX = 765f;     
    public float canonMoveSpeed = 20f;    
    
    // ASCENSION SETTINGS
    [Header("Sequence Step 1: Ascent")]
    public float ascensionTime = 2.0f;    // How long they float before flashing
    public float ascensionSpeed = 5f;     // How fast they move up

    [Header("Sequence Step 2: The Flash")]
    public GameObject flashPanel;         // A white UI Panel that covers the screen
    public float flashDuration = 0.2f;    // How fast the flash is

    [Header("Sequence Step 3: Stop Motion")]
    public Image stopMotionOverlayImage;  // The UI Image where the animation plays
    public Sprite[] animationFrames;      // Drag your frames here
    public float framesPerSecond = 12f;   
    public float stopMotionDuration = 4f; 

    // State Machine
    private enum MoveState { Intro, WaitingForSignal, Sprinting, FinalApproach, WaitingForCanon, MoveToCanon, Ascending, Done }
    private MoveState currentState = MoveState.Intro;

    void Start()
    {
        if (parentSprite == null) parentSprite = GetComponent<SpriteRenderer>();
        
        // Ensure visuals are off at start
        if (flashPanel != null) flashPanel.SetActive(false);
        if (stopMotionOverlayImage != null) stopMotionOverlayImage.gameObject.SetActive(false);
    }

    void Update()
    {
        switch (currentState)
        {
            case MoveState.Intro:
                MoveToTarget(initialStopX, initialSpeed, () => {
                    currentState = MoveState.WaitingForSignal;
                    if(playerScript != null) playerScript.UnlockMovement();
                });
                break;

            case MoveState.WaitingForSignal:
                if (playerScript != null && playerScript.transform.position.x >= sprintTriggerX)
                    currentState = MoveState.Sprinting;
                break;

            case MoveState.Sprinting:
                MoveToTarget(sprintTargetX, sprintSpeed, () => currentState = MoveState.FinalApproach);
                break;

            case MoveState.FinalApproach:
                MoveToTarget(meetingPointX, approachSpeed, () => {
                    currentState = MoveState.WaitingForCanon;
                    Debug.Log("[ParentsMovement] OnParentReachedFinalPosition fired");
                    OnParentReachedFinalPosition?.Invoke(this, EventArgs.Empty);
                });
                break;

            case MoveState.WaitingForCanon:
                if (playerScript != null && playerScript.transform.position.x >= canonTriggerX)
                    currentState = MoveState.MoveToCanon;
                break;

            case MoveState.MoveToCanon:
                MoveToTarget(canonTargetX, canonMoveSpeed, () => {
                    currentState = MoveState.Ascending;
                    StartCoroutine(CinematicSequence());
                });
                break;
        }
    }

    void MoveToTarget(float targetX, float moveSpeed, Action onComplete)
    {
        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        if (Vector3.Distance(transform.position, targetPos) < 0.01f) onComplete?.Invoke();
    }

    // --- THE CINEMATIC SEQUENCE ---
    IEnumerator CinematicSequence()
    {
        Debug.Log("1. Parents Ascending...");
        
        // STEP 1: FLOAT UP
        float timer = 0f;
        while (timer < ascensionTime)
        {
            timer += Time.deltaTime;
            transform.position += Vector3.up * ascensionSpeed * Time.deltaTime;
            yield return null;
        }

        // STEP 2: FLASH!
        Debug.Log("2. Flash Triggered!");
        if (flashPanel != null) flashPanel.SetActive(true);
        
        // Turn off the parents while the screen is white (hidden by flash)
        if (parentSprite != null) parentSprite.enabled = false;

        yield return new WaitForSeconds(flashDuration);
        
        if (flashPanel != null) flashPanel.SetActive(false);

        // STEP 3: STOP MOTION OVERLAY
        Debug.Log("3. Playing Stop Motion.");
        if (stopMotionOverlayImage != null)
        {
            stopMotionOverlayImage.gameObject.SetActive(true);
            
            float animTimer = 0f;
            while (animTimer < stopMotionDuration)
            {
                animTimer += Time.deltaTime;

                if (animationFrames != null && animationFrames.Length > 0)
                {
                    int index = (int)(animTimer * framesPerSecond);
                    index = index % animationFrames.Length;
                    stopMotionOverlayImage.sprite = animationFrames[index];
                }
                yield return null;
            }
            // Hide the overlay when done
            stopMotionOverlayImage.gameObject.SetActive(false);
        }

        OnStopMotionFinished?.Invoke();
        Destroy(gameObject);
    }
}