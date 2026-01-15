using UnityEngine;

public class ZoneVisualTrigger : MonoBehaviour
{
    [Header("Settings")]
    public Sprite effectSprite; // The sprite to show when inside
    
    [Tooltip("Which slot to use? (0 to 4)")]
    [Range(0, 4)] 
    public int layerIndex = 0; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if it's the Player
        if (other.CompareTag("Player")) 
        {
            AvatarVisuals avatar = other.GetComponent<AvatarVisuals>();
            if (avatar != null)
            {
                // Turn ON the visual
                avatar.SetTempLayer(layerIndex, effectSprite);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Check if it's the Player
        if (other.CompareTag("Player"))
        {
            AvatarVisuals avatar = other.GetComponent<AvatarVisuals>();
            if (avatar != null)
            {
                // Turn OFF the visual
                avatar.ClearTempLayer(layerIndex);
            }
        }
    }
}