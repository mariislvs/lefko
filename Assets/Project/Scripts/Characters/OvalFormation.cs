using UnityEngine;

public class OvalFormation : MonoBehaviour
{
    [Header("Oval Shape")]
    public float width = 5f;
    public float height = 2f;
    
    [Header("Movement")]
    public float speed = 1f;
    public bool clockwise = true;

    [Header("Behavior")]
    public bool distributeEvenly = true; 
    public bool rotateObjects = false;

    // --- NEW: Toggle to stop the spin ---
    private bool isSpinning = true; 
    private float timer;

    void Update()
    {
        // 1. If we stopped spinning, do nothing.
        if (!isSpinning) return;

        // 2. Increment timer
        if (clockwise) timer -= Time.deltaTime * speed;
        else timer += Time.deltaTime * speed;

        int childCount = transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            Transform child = transform.GetChild(i);

            float angleStep = distributeEvenly ? (2f * Mathf.PI / childCount) : 0.5f;
            float currentAngle = timer + (i * angleStep);

            float x = Mathf.Cos(currentAngle) * width;
            float y = Mathf.Sin(currentAngle) * height;

            child.localPosition = new Vector3(x, y, 0f);

            if (rotateObjects)
            {
                float zAngle = (currentAngle * Mathf.Rad2Deg) + 90f; 
                child.localRotation = Quaternion.Euler(0, 0, zAngle);
            }
        }
    }

    // --- NEW: Called by the chosen hobby ---
    public void FreezeAndLockOthers(GameObject chosenHobby)
    {
        // 1. Stop the oval spin
        isSpinning = false;

        // 2. Loop through all children
        foreach (Transform child in transform)
        {
            // Skip the one we just picked
            if (child.gameObject == chosenHobby) continue;

            // Find the InteractableObject on the siblings and Lock them
            InteractableObject interactable = child.GetComponent<InteractableObject>();
            if (interactable != null)
            {
                interactable.ForceLock(); // This turns off their E prompt and collider
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        float step = 0.1f;
        for (float angle = 0; angle < 2 * Mathf.PI; angle += step)
        {
            float x1 = Mathf.Cos(angle) * width;
            float y1 = Mathf.Sin(angle) * height;
            Vector3 point1 = transform.TransformPoint(new Vector3(x1, y1, 0));

            float x2 = Mathf.Cos(angle + step) * width;
            float y2 = Mathf.Sin(angle + step) * height;
            Vector3 point2 = transform.TransformPoint(new Vector3(x2, y2, 0));

            Gizmos.DrawLine(point1, point2);
        }
    }
}