using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PlayerAscension : MonoBehaviour
{
    public float triggerX = 975f;

    [Header("Ascension Settings")]
    public float ascensionTime = 2f;
    public float ascensionSpeed = 5f;

    [Header("Fade Settings")]
    public CanvasGroup fadePanel;
    public float fadeDuration = 1.5f;

    private bool sequenceStarted = false;
    private PlayerMovement movement;
    private SpriteRenderer playerSprite;

   void Start()
{
    movement = GetComponent<PlayerMovement>();
    playerSprite = GetComponentInChildren<SpriteRenderer>();

    if (fadePanel != null)
{
    fadePanel.alpha = 0f;
    fadePanel.blocksRaycasts = false;   // important!
    fadePanel.interactable = false;     // also important!
    fadePanel.gameObject.SetActive(false);
}

}


    void Update()
    {
        if (!sequenceStarted && transform.position.x >= triggerX)
        {
            sequenceStarted = true;
            StartCoroutine(AscensionSequence());
        }
    }

    IEnumerator AscensionSequence()
    {
        // Stop player movement
        movement.enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        // STEP 1: FLOAT UP
        float timer = 0f;
        while (timer < ascensionTime)
        {
            timer += Time.deltaTime;
            transform.position += Vector3.up * ascensionSpeed * Time.deltaTime;
            yield return null;
        }

        // STEP 3: FADE TO WHITE
        yield return StartCoroutine(FadeToWhite());

        // STEP 4: RESTART GAME
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

 IEnumerator FadeToWhite()
{
    fadePanel.gameObject.SetActive(true);
    fadePanel.blocksRaycasts = true;
    fadePanel.interactable = true;

    float t = 0f;

    while (t < fadeDuration)
    {
        t += Time.deltaTime;
        fadePanel.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
        yield return null;
    }

    fadePanel.alpha = 1f;
}


}

