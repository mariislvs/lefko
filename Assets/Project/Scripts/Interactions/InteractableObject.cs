using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    public enum InteractionType 
    { 
        Pet, Friend, MoralBully, MoralVictim, SocialGroup1, SocialGroup2, 
        Hobby1, Hobby2, Hobby3, Hobby4, Hobby5, Hobby6, Hobby7,
        Love, Culture,
        Substance,
        EmpathyRedemption
    }

    public InteractionType interactionType;

    [Header("UI Feedback")]
    [SerializeField] private GameObject interactionPrompt;

    [Header("Mutual Exclusivity")]
    public InteractableObject linkedInteractable; 

    // Internal flags
    private bool isPlayerInRange = false;
    private GameObject playerObject;
    private bool interactionLocked = false; 

    void Start()
    {
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
    }

    void Update()
    {
        if (interactionLocked) return;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TriggerInteraction(playerObject);
        }
    }

    public void ForceLock()
    {
        interactionLocked = true;
        if (interactionPrompt != null) interactionPrompt.SetActive(false);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }

    public void Unlock()
    {
        interactionLocked = false;
        
        // 1. Re-enable the collider so physics work again
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        // 2. FORCE CHECK: Are we already standing next to the player?
        // We find the player manually to double-check distance
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Check distance (adjust 3.0f if your player is very small/large)
            float dist = Vector2.Distance(transform.position, player.transform.position);
            
            if (dist < 3.0f) 
            {
                isPlayerInRange = true;
                playerObject = player;
                TogglePrompt(true, player); // Force the UI on
            }
        }
    }

    public void TogglePrompt(bool show, GameObject player = null)
    {
        if (interactionLocked)
        {
            if (interactionPrompt != null) interactionPrompt.SetActive(false);
            return;
        }

        if (show && player != null)
        {
            AvatarVisuals visuals = player.GetComponent<AvatarVisuals>();
            if (visuals != null)
            {
                // A. Pet Check
                if (interactionType == InteractionType.Pet && visuals.hasPet) 
                { ForceLock(); return; }

                // B. Moral/Social/Hobby Checks
                bool shouldHide = false;
                if ((interactionType == InteractionType.MoralBully || interactionType == InteractionType.MoralVictim) && visuals.currentMoral != AvatarVisuals.MoralState.None) shouldHide = true;
                if ((interactionType == InteractionType.SocialGroup1 || interactionType == InteractionType.SocialGroup2) && visuals.currentSocial != AvatarVisuals.SocialState.None) shouldHide = true;
                
                bool isHobby = interactionType >= InteractionType.Hobby1 && interactionType <= InteractionType.Hobby7;
                if (isHobby && visuals.currentHobby != AvatarVisuals.HobbyType.None) shouldHide = true;

                if (shouldHide)
                {
                    if (interactionPrompt != null) interactionPrompt.SetActive(false);
                    return;
                }
            }
        }

        if (interactionPrompt != null) interactionPrompt.SetActive(show);
    }

    public void TriggerInteraction(GameObject player)
    {
        AvatarVisuals visuals = player.GetComponent<AvatarVisuals>(); 
        if (visuals == null) visuals = player.GetComponentInChildren<AvatarVisuals>();

        if (visuals != null)
        {
            bool interactionSuccessful = false;

            // HANDLE STATE CHANGES AND ANIMATIONS HERE
            switch (interactionType)
            {
                // --- PET ---
                case InteractionType.Pet:
                    if (!visuals.hasPet) 
                    { 
                        visuals.hasPet = true; 
                        PetController p = GetComponent<PetController>(); 
                        if (p) p.ActivatePetMovement(player);
                        interactionSuccessful = true; 
                    } 
                    break;

                // --- FRIEND ---
                case InteractionType.Friend:
                    visuals.hasChildhoodFriend = true; 
                    AmigoController a = GetComponent<AmigoController>(); 
                    if (a) a.ActivateAmigoSpin(player);
                    interactionSuccessful = true; 
                    break;

                // --- MORAL ---
                case InteractionType.MoralBully:
                    if (visuals.currentMoral == AvatarVisuals.MoralState.None) 
                    { 
                        visuals.currentMoral = AvatarVisuals.MoralState.Bully; 
                        BullyController b = GetComponent<BullyController>(); 
                        if (b) b.ActivateBully(player);
                        interactionSuccessful = true; 
                    } 
                    break;

                case InteractionType.MoralVictim:
                    if (visuals.currentMoral == AvatarVisuals.MoralState.None) 
                    { 
                        visuals.currentMoral = AvatarVisuals.MoralState.Victim; 
                        VictimController v = GetComponent<VictimController>(); 
                        if (v) v.ActivateVictim(player);
                        interactionSuccessful = true; 
                    } 
                    break;

                // --- SOCIAL ---
                case InteractionType.SocialGroup1:
                    if (visuals.currentSocial == AvatarVisuals.SocialState.None) 
                    { 
                        visuals.currentSocial = AvatarVisuals.SocialState.Group1; 
                        SocialGroupController s = GetComponent<SocialGroupController>(); 
                        if (s) s.ActivateGroup(player);
                        interactionSuccessful = true; 
                    } 
                    break;

                case InteractionType.SocialGroup2:
                    if (visuals.currentSocial == AvatarVisuals.SocialState.None) 
                    { 
                        visuals.currentSocial = AvatarVisuals.SocialState.Group2; 
                        SocialGroupController s = GetComponent<SocialGroupController>(); 
                        if (s) s.ActivateGroup(player);
                        interactionSuccessful = true; 
                    } 
                    break;
                
                // --- HOBBIES (Grouped Logic) ---
                case InteractionType.Hobby1:
                case InteractionType.Hobby2:
                case InteractionType.Hobby3:
                case InteractionType.Hobby4:
                case InteractionType.Hobby5:
                case InteractionType.Hobby6:
                case InteractionType.Hobby7:
                    if (visuals.currentHobby == AvatarVisuals.HobbyType.None) 
                    { 
                        // Convert InteractionType to HobbyType (Simplified mapping)
                        // Note: Ensure your Enum order matches, or map manually if needed.
                        // For now, we assume simple assignment works if enums align, 
                        // or we just set it based on the specific case.
                        if (interactionType == InteractionType.Hobby1) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby1;
                        if (interactionType == InteractionType.Hobby2) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby2;
                        if (interactionType == InteractionType.Hobby3) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby3;
                        if (interactionType == InteractionType.Hobby4) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby4;
                        if (interactionType == InteractionType.Hobby5) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby5;
                        if (interactionType == InteractionType.Hobby6) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby6;
                        if (interactionType == InteractionType.Hobby7) visuals.currentHobby = AvatarVisuals.HobbyType.Hobby7;

                        // Trigger Hobby Animation
                        HobbyController h = GetComponent<HobbyController>(); 
                        if (h) h.ActivateHobby(player); 
                        
                        // Freeze Parent Oval
                        OvalFormation o = GetComponentInParent<OvalFormation>(); 
                        if (o) o.FreezeAndLockOthers(gameObject);

                        interactionSuccessful = true; 
                    } 
                    break;

                // --- SUBSTANCE ---
                case InteractionType.Substance:
                    SubstanceController substance = GetComponent<SubstanceController>();
                    if (substance != null) substance.ActivateSubstance(player);
                    interactionSuccessful = true;
                    break;

                // --- EMPATHY REDEMPTION ---
                case InteractionType.EmpathyRedemption:
                    if (visuals.currentMoral == AvatarVisuals.MoralState.Bully)
                    {
                        visuals.currentMoral = AvatarVisuals.MoralState.Victim;
                    }
                    
                    RedeemableFriend friendScript = GetComponent<RedeemableFriend>();
                    if (friendScript != null) friendScript.ActivateHug(player);
                    
                    interactionSuccessful = true;
                    break;
                    case InteractionType.Love:
                        if (!visuals.hasPartner)
                        {
                            visuals.hasPartner = true;

                            LoveInteraction love = GetComponent<LoveInteraction>();
                            if (love != null)
                            {
                                love.StartInteractionFromInteractable(player);
                            }

                            interactionSuccessful = true;
                        }
                        break;


                     case InteractionType.Culture:
                    visuals.hasCulture = true; 
                    interactionSuccessful = true; 
                    break;

            }

            // --- HOUSEKEEPING (LOCKING & VISUALS) ---
            if (interactionSuccessful)
            {
                visuals.UpdateVisuals();

                // LOCKING LOGIC
                bool isRepeatable = (interactionType == InteractionType.Friend || interactionType == InteractionType.Culture);

                if (isRepeatable)
                {
                    TogglePrompt(false);
                }
                else
                {
                    ForceLock(); // Lock Self
                    if (linkedInteractable != null) linkedInteractable.ForceLock(); 
                }

                Debug.Log($"Interaction Successful: {interactionType}");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (interactionLocked) return;
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerObject = other.gameObject;
            TogglePrompt(true, playerObject);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (interactionLocked) return;
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            playerObject = null;
            TogglePrompt(false); 
        }
    }


}