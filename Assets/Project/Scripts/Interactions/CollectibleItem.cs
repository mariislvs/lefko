    using UnityEngine;

    public class CollectibleItem : MonoBehaviour
    {
        [Header("Feedback (Optional)")]
        public GameObject pickupEffect; // Drag a particle prefab here (like sparkles)
        public AudioClip pickupSound;   // Drag your "Ding!" sound here
        [Range(0f, 1f)] public float soundVolume = 1f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Only the player can pick this up
            if (other.CompareTag("Player"))
            {
                Collect();
            }
        }

    void Collect()
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        // Notify parent Work controller, if present
        Work workController = GetComponentInParent<Work>();
        if (workController != null)
        {
            workController.NotifyCoinCollected();
        }

        Destroy(gameObject);
    }
}