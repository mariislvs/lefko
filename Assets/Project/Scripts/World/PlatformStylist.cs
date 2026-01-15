using UnityEngine;
using System.Collections.Generic;

public class PlatformStylist : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("For Intro: Drag your Style Profile here to force a specific look.")]
    public PhaseStyleData manualOverride; 

    [Tooltip("For Generator: The list of available styles is passed here automatically.")]
    public List<PhaseStyleData> availableStyles = new List<PhaseStyleData>();

    [Header("Layer Settings")]
    public string sortingLayerName = "Ground";
    public string physicsLayerName = "Ground";

    void Start()
    {
        ApplyStyleNow();
    }

    public void ApplyStyleNow()
    {
        PhaseStyleData selectedStyle = null;

        // 1. DETERMINE WHICH STYLE TO USE
        if (manualOverride != null)
        {
            selectedStyle = manualOverride;
        }
        else if (availableStyles != null && availableStyles.Count > 0)
        {
            selectedStyle = availableStyles[Random.Range(0, availableStyles.Count)];
        }

        if (selectedStyle == null || selectedStyle.platformPrefabs.Count == 0) return;

        // 2. FIND MARKERS AND SWAP THEM
        PlatformMarker[] markers = GetComponentsInChildren<PlatformMarker>();
        int physicsLayerID = LayerMask.NameToLayer(physicsLayerName);

        foreach (PlatformMarker marker in markers)
        {
            GameObject prefab = selectedStyle.platformPrefabs[Random.Range(0, selectedStyle.platformPrefabs.Count)];

            // Spawn
            GameObject newPlatform = Instantiate(prefab, marker.transform.position, marker.transform.rotation, transform);

            // --- FORCE Z POSITION TO 0 ---
            // This prevents it from getting lost behind the background if the marker was slightly off
            Vector3 pos = newPlatform.transform.position;
            newPlatform.transform.position = new Vector3(pos.x, pos.y, 0f);

            // --- APPLY LAYERS (VISUAL & PHYSICS) ---
            ApplyLayers(newPlatform, sortingLayerName, physicsLayerID);

            // Cleanup marker
            Destroy(marker.gameObject);
        }
    }

    // Helper function to recursively set layers on the parent and all children
    private void ApplyLayers(GameObject obj, string sortLayer, int physicsLayer)
    {
        // Set Physics Layer (So player can stand on it)
        obj.layer = physicsLayer;

        // Set Visual Layer (So it renders in front of background)
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = sortLayer;
            // We usually leave Order alone (0), or you can force it if needed.
        }

        foreach (Transform child in obj.transform)
        {
            ApplyLayers(child.gameObject, sortLayer, physicsLayer);
        }
    }
}