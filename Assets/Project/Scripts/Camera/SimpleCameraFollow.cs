using UnityEngine;

public class SimpleCameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Settings")]
    public float smoothSpeed = 0.125f;
    public Vector3 offset;

    [Header("Y-Axis Control")]
    public float fixedY = 0f;
    [Tooltip("If true, camera follows the player falling from the sky, but stops once it hits Fixed Y.")]
    public bool allowIntroDrop = true;

    [Header("Debug Info")]
    [SerializeField] private float minX = -Mathf.Infinity; 
    [SerializeField] private float maxX = 1000f; 


    private float currentTargetY; 
    private Camera cam; 

    void Start()
    {
        cam = GetComponent<Camera>(); 
        
        if (player == null) return;

        if (offset == Vector3.zero)
            offset = transform.position - player.position;

        currentTargetY = transform.position.y;
        if (!allowIntroDrop) currentTargetY = fixedY;

        float startX = player.position.x + offset.x;
        transform.position = new Vector3(startX, transform.position.y, transform.position.z);
    }

    public void UpdateMinX(float newMinX)
    {
        if (newMinX > minX) 
        {
            minX = newMinX;
            Debug.Log($"[Camera] Wall Updated to: {minX}");
        }
    }

    public void UpdateMaxX(float newMaxX)
    {
        maxX = newMaxX;
    }
 

    void LateUpdate()
    {
        if (player == null) return;

    float camHeight = 2f * cam.orthographicSize;
    float camWidth = camHeight * cam.aspect;
    float halfWidth = camWidth / 2f;

    float targetX = player.position.x + offset.x;

    float leftLimit = minX + halfWidth;
    float rightLimit = maxX - halfWidth;

    float constrainedX = Mathf.Clamp(targetX, leftLimit, rightLimit);

    float nextX = Mathf.Lerp(transform.position.x, constrainedX, smoothSpeed);

    float playerIdealY = player.position.y + offset.y;
    if (playerIdealY < currentTargetY)
        currentTargetY = playerIdealY;

    float finalY = Mathf.Max(currentTargetY, fixedY);

    transform.position = new Vector3(nextX, finalY, transform.position.z);
    }
}
