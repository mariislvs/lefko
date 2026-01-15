using UnityEngine;

public class AvatarVisuals : MonoBehaviour
{
    [Header("0. The Base Layer")]
    public SpriteRenderer baseRenderer;
    public Sprite baseSprite;

    [Header("1. Scene Components")]
    public SpriteRenderer petRenderer;
    public SpriteRenderer friendRenderer;
    public SpriteRenderer moralRenderer;
    public SpriteRenderer socialRenderer;
    public SpriteRenderer hobbyRenderer;
    public SpriteRenderer loveRenderer;
    public SpriteRenderer cultureRenderer;

    [Header("2. Art Assets")]
    public Sprite petSprite;
    public Sprite friendSprite;
    public Sprite moralBullySprite;
    public Sprite moralVictimSprite;
    public Sprite socialGroup1Sprite;
    public Sprite socialGroup2Sprite;
    public Sprite loveSprite;
    public Sprite cultureSprite;
    public Sprite[] hobbySprites; 

    [Header("3. Current State")]
    public bool hasPet = false;
    public bool hasChildhoodFriend = false;
    public enum MoralState { None, Bully, Victim }
    public MoralState currentMoral = MoralState.None;
    public enum SocialState { None, Group1, Group2 }
    public SocialState currentSocial = SocialState.None;
    public enum HobbyType { None, Hobby1, Hobby2, Hobby3, Hobby4, Hobby5, Hobby6, Hobby7 }
    public HobbyType currentHobby = HobbyType.None;
    public bool hasPartner = false;
    public bool hasCulture = false;

    // --- NEW SECTION ---
    [Header("4. Temporary Layers (Zone Effects)")]
    // Drag 5 empty SpriteRenderers here in the Inspector
    public SpriteRenderer[] tempRenderers = new SpriteRenderer[5]; 
    // Internal memory of what sprite is currently in which slot
    private Sprite[] currentTempSprites = new Sprite[5]; 

    void OnValidate() { UpdateVisuals(); }
    void Update() { UpdateVisuals(); }

    // --- NEW PUBLIC METHODS FOR ZONES ---
    public void SetTempLayer(int index, Sprite sprite)
    {
        if (index >= 0 && index < currentTempSprites.Length)
        {
            currentTempSprites[index] = sprite;
            UpdateVisuals(); // Force immediate update
        }
    }

    public void ClearTempLayer(int index)
    {
        if (index >= 0 && index < currentTempSprites.Length)
        {
            currentTempSprites[index] = null;
            UpdateVisuals();
        }
    }

    public void UpdateVisuals()
    {
        // Helper function
        void UpdateLayer(SpriteRenderer r, Sprite s, bool condition)
        {
            if (r != null)
            {
                r.sprite = condition ? s : null;
                r.enabled = (r.sprite != null); 
            }
        }

        // 0. BASE
        if (baseRenderer != null)
        {
            baseRenderer.sprite = baseSprite;
            baseRenderer.enabled = (baseSprite != null);
        }

        // 1. PET
        UpdateLayer(petRenderer, petSprite, hasPet);

        // 2. FRIEND
        UpdateLayer(friendRenderer, friendSprite, hasChildhoodFriend);

        // 3. MORAL
        Sprite moralS = null;
        if (currentMoral == MoralState.Bully) moralS = moralBullySprite;
        else if (currentMoral == MoralState.Victim) moralS = moralVictimSprite;
        UpdateLayer(moralRenderer, moralS, currentMoral != MoralState.None);

        // 4. SOCIAL
        Sprite socialS = null;
        if (currentSocial == SocialState.Group1) socialS = socialGroup1Sprite;
        else if (currentSocial == SocialState.Group2) socialS = socialGroup2Sprite;
        UpdateLayer(socialRenderer, socialS, currentSocial != SocialState.None);

        // 5. HOBBY
        Sprite hobbyS = null;
        int hIndex = (int)currentHobby - 1;
        if (hIndex >= 0 && hIndex < hobbySprites.Length) hobbyS = hobbySprites[hIndex];
        UpdateLayer(hobbyRenderer, hobbyS, currentHobby != HobbyType.None);

        // 6. LOVE
        UpdateLayer(loveRenderer, loveSprite, hasPartner);

        // 7. CULTURE
        UpdateLayer(cultureRenderer, cultureSprite, hasCulture);

        // --- NEW: 8. TEMPORARY LAYERS ---
        for (int i = 0; i < tempRenderers.Length; i++)
        {
            // We check if the renderer exists AND if we have a sprite assigned for this slot
            if (tempRenderers[i] != null)
            {
                tempRenderers[i].sprite = currentTempSprites[i];
                tempRenderers[i].enabled = (currentTempSprites[i] != null);
            }
        }
    }
}