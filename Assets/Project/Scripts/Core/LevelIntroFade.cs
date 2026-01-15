using UnityEngine;

public class LevelIntroFade : MonoBehaviour
{
    public CanvasGroup overlay;
    public float fadeTime = 1f;

    void Start()
    {
        if (overlay == null) return;
        overlay.alpha = 1f;
        overlay.blocksRaycasts = true;
        StartCoroutine(FadeOut());
    }

    System.Collections.IEnumerator FadeOut()
    {
        float t = 0f;

        while (t < fadeTime)
        {
            t += Time.deltaTime;
            overlay.alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            yield return null;
        }

        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;
        overlay.gameObject.SetActive(false);
    }
}
