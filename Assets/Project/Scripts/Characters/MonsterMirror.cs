using UnityEngine;

public class MonsterMirror : MonoBehaviour
{
    public AvatarVisuals playerSource; 
    public AvatarVisuals monsterDestination;

    void Start()
    {
        if (monsterDestination == null) monsterDestination = GetComponent<AvatarVisuals>();
    }

    void LateUpdate()
    {
        if (playerSource == null || monsterDestination == null) return;

        // 1. SYNC DATA
        monsterDestination.hasPet = playerSource.hasPet;
        monsterDestination.hasChildhoodFriend = playerSource.hasChildhoodFriend;
        // ... (Copy the rest if needed, but let's focus on Pet for now) ...
        monsterDestination.currentMoral = playerSource.currentMoral;

        // 2. DEBUG LOGGING
        // This will print to the console ONLY if the Player has the pet.
        if (playerSource.hasPet)
        {
            if (monsterDestination.hasPet)
            {
                // Good! It copied.
                // If you see this but NO visuals, the issue is the SpriteRenderer (Step 3).
                Debug.Log("SUCCESS: Player has pet, and Monster copied it! Checking visuals...");
            }
            else
            {
                // Bad! The code failed to copy.
                Debug.LogError("FAILURE: Player has pet, but Monster refuses to take it!");
            }
        }
    }
}