using UnityEngine;
using UnityEngine.InputSystem; 
using System; 

public class PlayerMovement : MonoBehaviour
{
    [Header("UI")]
    public GameObject instructionPopup; 

    [Header("Run Settings")]
    public float moveSpeed = 14f;
    public float acceleration = 70f;
    public float deceleration = 60f;

    [Header("Jump Settings")]
    public float jumpForce = 22f;
    public float fallMultiplier = 4f;
    public float lowJumpMultiplier = 3f;

    [Header("Limits")]
    public float ceilingY = 15f; 

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float checkRadius = 0.3f;
    public LayerMask whatIsGround;

    public event EventHandler OnPlayerReachedInteractable;
    public event EventHandler OnPlayerLeftInteractable;
    public event Action OnFirstLanding; 

   public GameObject instructionSoundObject; // assign in Inspector
    public AudioSource instructionAudioSource;
    public AudioClip instructionAppearSound;

    private InteractableObject currentInteractable; 

    private Rigidbody2D rb; 
    private bool isGrounded;
    private float moveInput;
    private bool jumpPressed;
    private bool jumpHeld;
    
    private bool hasLandedOnce = false; 
    private bool ceilingEnabled = false;

    private bool canMove = false; 
    private float minX = 0f;
    private float maxX = 1000f; 


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; 

        if (instructionPopup != null) instructionPopup.SetActive(false);
    }


public void UnlockMovement()
{
    canMove = true;

    if (instructionPopup != null)
    {
        instructionPopup.SetActive(true);
        Debug.Log("Player Unlocked! Instructions shown.");
    }

    if (instructionSoundObject != null)
        instructionSoundObject.SetActive(true);

    if (instructionAudioSource != null && instructionAppearSound != null)
        instructionAudioSource.PlayOneShot(instructionAppearSound);
}


    void Update()
    {
        HandleInput();
    }

    void FixedUpdate()
    {
        HandlePhysics();
        HandleGravity();
        HandleCeiling();
        // HandleLeftWall(); 
        HandleBoundaries();
}


    void HandleCeiling()
    {
        if (!ceilingEnabled)
        {
            if (rb.position.y < ceilingY)
            {
                ceilingEnabled = true; 
            }
            return; 
        }

        if (rb.position.y > ceilingY)
        {
            rb.position = new Vector2(rb.position.x, ceilingY);

            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            }
        }
    }

    public void InteractWithCurrentObject()
    {
        if (currentInteractable != null)
        {
            currentInteractable.TriggerInteraction(this.gameObject);
        }
    }

    void HandleInput()
    {
        if (!canMove) 
        {
            moveInput = 0f;
            jumpPressed = false;
            jumpHeld = false;
            return;
        }

        if (Keyboard.current != null)
        {
            float left = Keyboard.current.aKey.isPressed ? -1f : 0f;
            float right = Keyboard.current.dKey.isPressed ? 1f : 0f;
            moveInput = left + right; 

            if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
            {
                jumpPressed = true;
            }
            jumpHeld = Keyboard.current.spaceKey.isPressed;

            if (instructionPopup != null && instructionPopup.activeSelf)
            {
                if (moveInput != 0 || jumpPressed)
                {
                    instructionPopup.SetActive(false);
                }
            }
        }
    }

    void HandlePhysics()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, whatIsGround);

        if (isGrounded && !hasLandedOnce)
        {
            hasLandedOnce = true; 
            OnFirstLanding?.Invoke();
        }

        float targetSpeed = moveInput * moveSpeed;
        float currentX = rb.linearVelocity.x; 
        float speedDif = targetSpeed - currentX;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        float movement = speedDif * accelRate;

        rb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        if (jumpPressed)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpPressed = false; 
        } 
    }

    void HandleGravity()
    {
        if (rb.linearVelocity.y < 0) 
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !jumpHeld)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            OnPlayerReachedInteractable?.Invoke(this, EventArgs.Empty);
            currentInteractable = other.GetComponent<InteractableObject>();
            if (currentInteractable != null)
            {
                currentInteractable.TogglePrompt(true);
            } 
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Interactable"))
        {
            OnPlayerLeftInteractable?.Invoke(this, EventArgs.Empty);
            if (currentInteractable != null)
            {
                currentInteractable.TogglePrompt(false);
                currentInteractable = null;
            }  
        }
    }

    public void SetMinX(float newMinX)
    {
        if (newMinX > minX)
        {
            minX = newMinX;
        }
    }

   public void SetMaxX(float newMaxX)
    {
        maxX = newMaxX;
    }



    /*void HandleLeftWall()
    {
        if (rb.position.x < minX)
        {
            rb.position = new Vector2(minX, rb.position.y);

            if (rb.linearVelocity.x < 0)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
        }
    } */

    void HandleBoundaries()
{
    float clampedX = Mathf.Clamp(rb.position.x, minX, maxX);

    if (clampedX != rb.position.x)
    {
        rb.position = new Vector2(clampedX, rb.position.y);

        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
}

}