using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    [Header("Settings")]
    public GameObject uiPrompt; // Drag a World Space Canvas Image ("Press E") here.
    public float interactionDistance = 2.0f;

    private Transform player;
    private bool isPlayerClose = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (uiPrompt != null) uiPrompt.SetActive(false);
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // 1. Check Distance
        if (dist <= interactionDistance)
        {
            if (!isPlayerClose)
            {
                isPlayerClose = true;
                if (uiPrompt != null) uiPrompt.SetActive(true); // Show "E"
            }

            // 2. Check Input
            if (Input.GetKeyDown(KeyCode.E))
            {
                PerformAction();
            }
        }
        else
        {
            if (isPlayerClose)
            {
                isPlayerClose = false;
                if (uiPrompt != null) uiPrompt.SetActive(false); // Hide "E"
            }
        }
    }

    void PerformAction()
    {
        Debug.Log("Interacted with " + gameObject.name);
        // Add your custom logic here (e.g., Play Animation, Add Score, Start Dialogue)
    }
}