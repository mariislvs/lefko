using UnityEngine;

[ExecuteInEditMode]
public class FixedCameraWidth : MonoBehaviour
{
    public float targetWidth = 5.0f; // The width you want in Unity Units

    void Update()
    {
        Camera cam = GetComponent<Camera>();
        if (cam.orthographic)
        {
            // Math: Size = (TargetWidth / AspectRatio) / 2
            float currentAspect = (float)Screen.width / Screen.height;
            cam.orthographicSize = (targetWidth / currentAspect) / 2f;
        }
    }
}