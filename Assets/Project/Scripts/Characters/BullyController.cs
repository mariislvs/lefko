using UnityEngine;
using System.Collections;

public class BullyController : MonoBehaviour
{
    [Header("Jump Settings")]
    public float jumpHeight = 1.0f;
    public float jumpDuration = 0.5f;
    public int jumpCount = 3;

    private Vector3 startPos;
    private bool isAnimating = false;

    void Start()
    {
        startPos = transform.position;
    }

    public void ActivateBully(GameObject player)
    {
        if (isAnimating) return;
        StartCoroutine(JumpRoutine());
    }

    IEnumerator JumpRoutine()
    {
        isAnimating = true;

        for (int i = 0; i < jumpCount; i++)
        {
            float timer = 0f;
            while (timer < jumpDuration)
            {
                timer += Time.deltaTime;
                float progress = timer / jumpDuration;

                // Simple Parabola (0 -> 1 -> 0)
                float yOffset = Mathf.Sin(progress * Mathf.PI) * jumpHeight;
                transform.position = startPos + new Vector3(0, yOffset, 0);

                yield return null;
            }
            // Ensure we land perfectly after each jump
            transform.position = startPos;
        }

        isAnimating = false;
    }
}