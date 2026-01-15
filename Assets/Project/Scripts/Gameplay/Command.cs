using UnityEngine;

public class Command : MonoBehaviour
{
    [Header("Object to Activate")]
    public GameObject objectToActivate;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip appearSound;

    private ParentsMovement parents;

    void Start()
    {
        parents = FindFirstObjectByType<ParentsMovement>();

        if (parents != null)
        {
            parents.OnParentReachedFinalPosition += HandleParentsArrival;
        }

        if (objectToActivate != null)
        {
            objectToActivate.SetActive(false);
        }
        Debug.Log("[Command] Received parent arrival event");

    }

   private void HandleParentsArrival(object sender, System.EventArgs e)
{
    Debug.Log("[Command] Handling parent arrival");

    if (objectToActivate != null)
    {
        Debug.Log("[Command] Before activation: object active? " + objectToActivate.activeSelf);
        objectToActivate.SetActive(true);
        Debug.Log("[Command] After activation: object active? " + objectToActivate.activeSelf);

    }
    else
    {
        Debug.LogWarning("[Command] Object to activate is NULL");
    }

    if (audioSource != null && appearSound != null)
    {
        audioSource.PlayOneShot(appearSound);
        Debug.Log("[Command] Sound played");
    }
    else
    {
        Debug.Log("[Command] Sound not played — missing audioSource or clip");
    }
}

    
}
