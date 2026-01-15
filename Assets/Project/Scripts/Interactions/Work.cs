using UnityEngine;

public class Work : MonoBehaviour
{
    [Header("Lock Area Settings")]
    public float lockMinX = 570f; 
    public float lockMaxX = 620f; 

    private int coinsRemaining;

    private PlayerMovement player;
    private SimpleCameraFollow cam;

    private bool lockActive = false;

    void Start()
    {
        coinsRemaining = GetComponentsInChildren<CollectibleItem>().Length;

        player = FindFirstObjectByType<PlayerMovement>();
        cam = FindFirstObjectByType<SimpleCameraFollow>();

        if (player == null || cam == null)
        {
            Debug.LogError("Work: Missing PlayerMovement or SimpleCameraFollow in scene.");
            return;
        }
    }

    public void NotifyCoinCollected()
    {
        coinsRemaining--;

        if (coinsRemaining <= 0)
        {
            ReleaseLock();
        }
    }

    private void ActivateLock()
    {
        if (lockActive) return;
        lockActive = true;

        player.SetMinX(lockMinX);
        player.SetMaxX(lockMaxX);

        cam.UpdateMinX(lockMinX);
        cam.UpdateMaxX(lockMaxX);

        Debug.Log("[Work] Lock activated. Collect all coins to proceed.");
    }

    private void ReleaseLock()
    {
    if (!lockActive) return;
    lockActive = false;

        player.SetMinX(530f);
        player.SetMaxX(1000f);

        cam.UpdateMinX(530f);
        cam.UpdateMaxX(1000f);

    Debug.Log("[Work] All coins collected! Camera unlocked.");
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
    if (other.CompareTag("Player") && !lockActive && coinsRemaining > 0)
    {
        ActivateLock();
    }
}

}
