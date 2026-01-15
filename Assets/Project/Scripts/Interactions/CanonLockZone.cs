using UnityEngine;

public class CanonLockZone : MonoBehaviour
{
    public float lockMinX = 740f;
    public float lockMaxX = 790f;
    public float cameraLockThresholdX = 765f;
    private bool cameraLocked = false;


    private bool lockActive = false;

    private PlayerMovement player;
    private SimpleCameraFollow cam;
    private ParentsMovement parents;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>();
        cam = FindFirstObjectByType<SimpleCameraFollow>();
        parents = FindFirstObjectByType<ParentsMovement>();

        if (parents != null)
        {
            parents.OnStopMotionFinished += ReleaseLock;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !lockActive)
        {
            ActivateLock();
        }
    }
    private void ActivateLock()
    {
        lockActive = true;

        // Lock player movement immediately
        player.SetMinX(lockMinX);
        player.SetMaxX(786f); // Prevent reaching EndTrigger at 790

        Debug.Log("[CanonLock] Player movement locked. Waiting to lock camera...");
    }


    private void ReleaseLock()
    {
        if (!lockActive) return;
        lockActive = false;

        // Unlock forward movement
        player.SetMaxX(1000f);
        cam.UpdateMaxX(1000f);

        // Prevent going backwards
        player.SetMinX(740f);
        cam.UpdateMinX(740f);

        Debug.Log("[CanonLock] Stop-motion finished. Lock released.");
    }
    void Update()
    {
        if (lockActive && !cameraLocked)
        {
            if (player.transform.position.x >= cameraLockThresholdX)
            {
                cameraLocked = true;

                cam.UpdateMinX(lockMinX);
                cam.UpdateMaxX(lockMaxX);

                Debug.Log("[CanonLock] Camera lock activated.");
            }
        }
    }

}
