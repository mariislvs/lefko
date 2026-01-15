using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Setup")]
    public PhaseProfile startingPhase;
    public Transform player;
    public GameObject exitTriggerPrefab; 
    public SpriteRenderer backgroundRenderer; 

    [Header("Settings")]
    public float chunkWidth = 10f;
    public int emptyStartChunks = 1; 
    public int emptyEndChunks = 1;   

    [Header("Height Settings")]
    public float groundY = -16.15f;   
    public float groundDecoOffset = 2.0f; 
    public float ceilingY = 4.5f;        
    public float ceilingDecoOffset = -1.0f; 

    private PhaseProfile currentProfileToGenerate;
    private Vector3 spawnOrigin = Vector3.zero; 
    private Sprite pendingBackground; 
    private Queue<GameObject> activePhases = new Queue<GameObject>();  

    private int phaseIndex = 0;
    private const int finalPhaseIndex = 10;   


    public void StartGeneration()
    {
        if (startingPhase == null) { Debug.LogError("No Starting Phase!"); return; }

        currentProfileToGenerate = startingPhase;
        spawnOrigin = new Vector3(0, groundY, 0);

        GenerateNextPhase(); 
        GenerateNextPhase(); 
        GenerateNextPhase(); 

        if (backgroundRenderer != null && startingPhase.backgroundImage != null)
        {
            backgroundRenderer.sprite = startingPhase.backgroundImage;
            backgroundRenderer.sortingLayerName = "Background";
            backgroundRenderer.sortingOrder = 0;
            ApplyBackgroundPosition(backgroundRenderer.transform, startingPhase);
        }
    }

    public void OnPhaseExitTriggered(float lockX)
    {
        Debug.Log($"[Generator] Received Lock Request for X: {lockX}");

        if (activePhases.Count > 3)
        {
            GameObject oldPhase = activePhases.Dequeue();
            Destroy(oldPhase);
        }

        if (pendingBackground != null && backgroundRenderer != null)
        {
            backgroundRenderer.sprite = pendingBackground;
        }

        // --- CAMERA UPDATE ---
        SimpleCameraFollow cam = FindFirstObjectByType<SimpleCameraFollow>();
        if (cam != null) 
        {
            Debug.Log("[Generator] Found Camera. Sending Update...");
            cam.UpdateMinX(lockX);
        }
        else
        {
            Debug.LogError("[Generator] CRITICAL: Could not find SimpleCameraFollow in scene!");
        }

        // --- PLAYER UPDATE ---
        PlayerMovement playerScript = FindFirstObjectByType<PlayerMovement>();
        if (playerScript != null) 
        {
            playerScript.SetMinX(lockX); 
        }

        GenerateNextPhase();
    }

    private void GenerateNextPhase()
    {
        if (currentProfileToGenerate == null) return;

        phaseIndex++;

        GameObject phaseParent = new GameObject("Phase_" + currentProfileToGenerate.phaseName);
        activePhases.Enqueue(phaseParent);

        if (currentProfileToGenerate.availableStyles != null && currentProfileToGenerate.availableStyles.Count > 0)
        {
            PlatformStylist stylist = phaseParent.AddComponent<PlatformStylist>();
            stylist.availableStyles = currentProfileToGenerate.availableStyles; 
        }

        PhaseStyleData groundStyle = null;
        PhaseStyleData ceilingStyle = null;

        if (currentProfileToGenerate.availableStyles != null && currentProfileToGenerate.availableStyles.Count > 0)
        {
            groundStyle = currentProfileToGenerate.availableStyles[Random.Range(0, currentProfileToGenerate.availableStyles.Count)];
            ceilingStyle = currentProfileToGenerate.availableStyles[Random.Range(0, currentProfileToGenerate.availableStyles.Count)];
        }

        SpawnWorldBackground(currentProfileToGenerate, phaseParent);

        if (currentProfileToGenerate.isCanon)
            SpawnCanonPhase(currentProfileToGenerate, phaseParent);
        else
            SpawnRandomPhase(currentProfileToGenerate, phaseParent, groundStyle, ceilingStyle);

        currentProfileToGenerate = currentProfileToGenerate.nextPhase;
    }

    private void SpawnCanonPhase(PhaseProfile profile, GameObject parent)
    {
        if (profile.floorPrefab == null) return;

        GameObject floor = Instantiate(profile.floorPrefab, parent.transform);
        float width = profile.phaseLength;
        float centerX = spawnOrigin.x + (width / 2f);
        
        floor.transform.position = new Vector3(centerX, groundY, 0);
        floor.transform.localScale = new Vector3(width, 1f, 1f);

        int groundLayer = LayerMask.NameToLayer("Ground");
        floor.layer = groundLayer; 
        ApplyVisualSorting(floor, "Ground", 0, groundLayer);

        if (phaseIndex < finalPhaseIndex)
        {
            SpawnTriggerAt(spawnOrigin.x + width, parent);
        }
        else
        {
        Debug.Log("[Generator] Final phase reached — no exit trigger spawned.");
        }

        spawnOrigin.x += width;
    }

   private void SpawnRandomPhase(PhaseProfile profile, GameObject parent, PhaseStyleData groundStyle, PhaseStyleData ceilingStyle)
{
    int totalChunks = profile.phaseLength * 2;
    float totalWidth = totalChunks * chunkWidth;

    SpawnPhaseFloor(profile, parent, totalWidth);

    int groundLayer = LayerMask.NameToLayer("Ground");
    Vector3 currentPhaseStart = spawnOrigin;

    // 1. Memory variables to track what we just spawned (-1 means nothing yet)
    int lastGroundIndex = -1;
    int lastCeilingIndex = -1;

    for (int i = 0; i < totalChunks; i++)
    {
        bool isAfterStart = i >= emptyStartChunks;
        bool isBeforeEnd = i < (totalChunks - emptyEndChunks);
        Vector3 chunkPos = currentPhaseStart + new Vector3(i * chunkWidth, 0, 0);

        if (isAfterStart && isBeforeEnd)
        {
            // --- GROUND SPAWNING ---
            if (groundStyle != null && groundStyle.groundPrefabs.Count > 0) 
            {
                if (UnityEngine.Random.value < profile.density) 
                {
                    int chosenIndex = 0;

                    // Only try to find a unique index if we have more than 1 option
                    if (groundStyle.groundPrefabs.Count > 1)
                    {
                        do
                        {
                            chosenIndex = UnityEngine.Random.Range(0, groundStyle.groundPrefabs.Count);
                        } 
                        while (chosenIndex == lastGroundIndex); // Reroll if it's the same as the last one
                    }
                    else
                    {
                        chosenIndex = 0; // If only 1 prefab exists, we must use it
                    }

                    // Update history
                    lastGroundIndex = chosenIndex;

                    GameObject prefabToSpawn = groundStyle.groundPrefabs[chosenIndex];
                    Vector3 finalSpawnPos = chunkPos;
                    finalSpawnPos.y = groundY + groundDecoOffset; 
                    
                    GameObject deco = Instantiate(prefabToSpawn, finalSpawnPos, Quaternion.identity, parent.transform);
                    float randomScale = UnityEngine.Random.Range(0.8f, 2.2f);
                    deco.transform.localScale *= randomScale; 
                    ApplyVisualSorting(deco, "Ground", 1, groundLayer);
                }
            }

            // --- CEILING SPAWNING ---
            if (ceilingStyle != null && ceilingStyle.ceilingPrefabs.Count > 0) 
            {
                if (UnityEngine.Random.value < profile.density) 
                {
                    int chosenIndex = 0;

                    if (ceilingStyle.ceilingPrefabs.Count > 1)
                    {
                        do
                        {
                            chosenIndex = UnityEngine.Random.Range(0, ceilingStyle.ceilingPrefabs.Count);
                        } 
                        while (chosenIndex == lastCeilingIndex); // Reroll if it's the same as the last one
                    }
                    else
                    {
                        chosenIndex = 0;
                    }

                    // Update history
                    lastCeilingIndex = chosenIndex;

                    GameObject prefabToSpawn = ceilingStyle.ceilingPrefabs[chosenIndex];
                    Vector3 finalSpawnPos = chunkPos;
                    finalSpawnPos.y = ceilingY + ceilingDecoOffset; 

                    GameObject deco = Instantiate(prefabToSpawn, finalSpawnPos, Quaternion.identity, parent.transform);
                    float randomScale = UnityEngine.Random.Range(0.8f, 2.2f);
                    deco.transform.localScale *= randomScale;
                    ApplyVisualSorting(deco, "Ground", 1, groundLayer);
                }
            }
        }
    }

    if (phaseIndex < finalPhaseIndex)
    {
        SpawnTriggerAt(spawnOrigin.x + totalWidth, parent);
    }
    else
    {
        Debug.Log("[Generator] Final phase reached — no exit trigger spawned.");
    }
    spawnOrigin.x += totalWidth;
}

    private void SpawnTriggerAt(float xPosition, GameObject parent)
    {
        if (exitTriggerPrefab == null) return;

        Vector3 triggerPos = new Vector3(xPosition, groundY, 0);
        GameObject newTrigger = Instantiate(exitTriggerPrefab, parent.transform);
        
        newTrigger.transform.position = triggerPos;
        newTrigger.transform.localScale = new Vector3(1f, 40f, 1f); 

        SetupTrigger(newTrigger.transform);
    }

    private void SpawnPhaseFloor(PhaseProfile profile, GameObject parent, float width)
    {
        if (profile.floorPrefab == null) return;

        GameObject floor = Instantiate(profile.floorPrefab, parent.transform);
        float centerX = spawnOrigin.x + (width / 2f);
        
        floor.transform.position = new Vector3(centerX, groundY, 0);
        floor.transform.localScale = new Vector3(width, 1f, 1f); 
        ApplyVisualSorting(floor, "Ground", 0, LayerMask.NameToLayer("Ground"));
    }

    private void ApplyVisualSorting(GameObject obj, string sortingLayerName, int order, int physicsLayer)
    {
        obj.layer = physicsLayer;
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder = order;
        }
        foreach (Transform child in obj.transform)
        {
            ApplyVisualSorting(child.gameObject, sortingLayerName, order, physicsLayer);
        }
    }

    private void SpawnWorldBackground(PhaseProfile profile, GameObject parent)
    {
        if (profile.backgroundImage == null) return;
        
        GameObject bgObj = new GameObject("Background_" + profile.phaseName);
        bgObj.transform.SetParent(parent.transform);
        SpriteRenderer sr = bgObj.AddComponent<SpriteRenderer>();
        sr.sprite = profile.backgroundImage;
        sr.sortingLayerName = "Background"; 
        sr.sortingOrder = 0; 
        ApplyBackgroundPosition(bgObj.transform, profile);
        pendingBackground = profile.backgroundImage;
    }
private void ApplyBackgroundPosition(Transform bgTransform, PhaseProfile profile)
{
    // Calculate the total width of the phase we are generating
    float phaseWidth = profile.isCanon ? (float)profile.phaseLength : (profile.phaseLength * chunkWidth * 2);
    
    SpriteRenderer sr = bgTransform.GetComponent<SpriteRenderer>();

    if (sr != null) 
    {
        // 1. Force Native Size (No stretching)
        bgTransform.localScale = Vector3.one;
        
        // 2. Ensure standard draw mode (Disable tiling/slicing)
        sr.drawMode = SpriteDrawMode.Simple;
    }

    // 3. Calculate the center position
    // X = Start of Phase + Half Length
    float centerX = spawnOrigin.x + (phaseWidth / 2f);

    // Y = 0f (This assumes your camera is centered at Y=0. 
    // If your camera is lower/higher, change 0f to match your Camera's Y position).
    float centerY = 0f; 

    // 4. Apply position (Z=10 pushes it to the back)
    bgTransform.position = new Vector3(centerX, centerY, 10f); 
}

    private void SetupTrigger(Transform triggerObj)
    {
        PhaseExitTrigger triggerScript = triggerObj.GetComponent<PhaseExitTrigger>();
        if (triggerScript == null) triggerScript = triggerObj.gameObject.AddComponent<PhaseExitTrigger>();
        triggerScript.generator = this;
    }
}