using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LoveInteraction : MonoBehaviour
{
    [Header("Setup")]
    public GameObject promptE; 

    [Header("Orbit Settings")]
    public float orbitSpeed = 600f;   
    public float orbitRadius = 1.5f;  

    [Header("Follow Settings")]
    public float followDurationX = 20f; 
    public Vector3 followOffset = new Vector3(-1.5f, 1f, 0f); 
    public float smoothSpeed = 5f;    

    [Header("Return Settings")]
    public float returnThreshold = 50f; 

    [Header("Woohoo / Offspring Settings")]
    public float secondPhaseDistance = 10f; 
    public float woohooSpinDuration = 2.0f; 
    public float woohooSpinSpeed = 1000f;   
    
    [Range(1, 10)] public int minOffspring = 1;
    [Range(1, 10)] public int maxOffspring = 5;

    public GameObject[] offspringPrefabs;   
    public Vector3 offspringBaseOffset = new Vector3(-2.5f, 0f, 0f); 

    [Header("Final Retreat Settings")]
    public float separationTriggerX = 450f; // When babies leave
    public float finalRetreatX = 420f;      // Where babies go

    [Header("Death Settings")]
    public float deathTriggerX = 730f;      // Triggers the pop
    public float popDuration = 0.3f;        // How fast they shrink/pop
    public GameObject popEffectPrefab;      // Optional: Drag a particle prefab here

    // Internal State
    private enum State { Idle, Orbiting, Following, Dropped, Returning, Woohoo, Family, Dying }
    private State currentState = State.Idle;
    
    private GameObject playerObj;
    private bool isPlayerInRange = false;
    private bool hasDroppedOnce = false; 
    private bool babiesHaveLeft = false; 
    
    private float currentAngle = 0f;
    private float startFollowX; 
    private float dropPointX;   

    private Rigidbody2D rb;
    private Collider2D col;

    private List<OffspringFollow> familyList = new List<OffspringFollow>();

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
        if (col != null) col.isTrigger = true;

        if (promptE != null) promptE.SetActive(false);
    }

    void Update()
    {
        if (currentState == State.Idle && isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            StartInteraction();
        }

        if (playerObj != null)
        {
            switch (currentState)
            {
                case State.Orbiting:
                    HandleOrbit();
                    break;
                case State.Following:
                    HandleFollow();
                    break;
                case State.Dropped:
                    CheckReturnDistance();
                    break;
                case State.Woohoo:
                    HandleWoohooSpin(); 
                    break;
                case State.Family:
                    HandleFamilyFollow(); 
                    break;
                case State.Dying:
                    // Do nothing, coroutine handles it
                    break;
            }
        }
    }

    void StartInteraction()
    {
        currentState = State.Orbiting;
        currentAngle = 0f; 
        if (promptE != null) promptE.SetActive(false); 
    }

    void HandleOrbit()
    {
        float step = orbitSpeed * Time.deltaTime;
        currentAngle += step;
        ApplyOrbitPosition(currentAngle, orbitRadius);

        if (currentAngle >= 360f)
        {
            StartFollowing();
        }
    }

    void StartFollowing()
    {
        currentState = State.Following;
        startFollowX = playerObj.transform.position.x; 
        
        if (rb != null) 
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero; 
            rb.angularVelocity = 0f;
        }
        if (col != null) col.isTrigger = true;
    }

    void HandleFollow()
    {
        Vector3 targetPos = playerObj.transform.position + followOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

        if (currentState == State.Following)
        {
            float distTraveled = Mathf.Abs(playerObj.transform.position.x - startFollowX);
            float limit = hasDroppedOnce ? secondPhaseDistance : followDurationX;

            if (distTraveled >= limit)
            {
                if (!hasDroppedOnce) DropObject();
                else StartWoohoo();
            }
        }
    }

    void HandleFamilyFollow()
    {
        // 1. Follow the player
        Vector3 targetPos = playerObj.transform.position + followOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

        // 2. Baby Separation Trigger (450)
        if (!babiesHaveLeft && transform.position.x >= separationTriggerX)
        {
            SendBabiesAway();
            babiesHaveLeft = true; 
        }

        // 3. NEW: Death Trigger (730)
        if (transform.position.x >= deathTriggerX)
        {
            StartCoroutine(PopAndDieRoutine());
        }
    }

    IEnumerator PopAndDieRoutine()
    {
        currentState = State.Dying; // Stops movement logic
        Debug.Log("Partner reached 730. Popping!");

        // Optional: Spawn a particle effect
        if (popEffectPrefab != null)
        {
            Instantiate(popEffectPrefab, transform.position, Quaternion.identity);
        }

        // The "Pop" Animation (Scale down rapidly)
        Vector3 initialScale = transform.localScale;
        float timer = 0f;

        while (timer < popDuration)
        {
            timer += Time.deltaTime;
            float t = timer / popDuration;
            // Lerp scale from Original to Zero
            transform.localScale = Vector3.Lerp(initialScale, Vector3.zero, t);
            yield return null;
        }

        transform.localScale = Vector3.zero; // Ensure it's gone
        Destroy(gameObject);
    }

    void SendBabiesAway()
    {
        Debug.Log("Reached 450! Sending offspring to safety (420). Partner stays with player.");
        
        foreach (var baby in familyList)
        {
            if (baby != null)
            {
                baby.GoToFinalSpot(finalRetreatX);
            }
        }
    }

    void DropObject()
    {
        currentState = State.Dropped;
        hasDroppedOnce = true; 
        dropPointX = playerObj.transform.position.x;
        
        if (rb != null) { rb.bodyType = RigidbodyType2D.Dynamic; rb.gravityScale = 1f; }
        if (col != null) { col.isTrigger = false; }
    }

    void CheckReturnDistance()
    {
        float distFromDrop = Mathf.Abs(playerObj.transform.position.x - dropPointX);
        if (distFromDrop >= returnThreshold)
        {
            StartFollowing(); 
        }
    }

    void StartWoohoo()
    {
        currentState = State.Woohoo;
        currentAngle = 0f;
        StartCoroutine(WoohooSequence());
    }

    void HandleWoohooSpin()
    {
        float step = woohooSpinSpeed * Time.deltaTime;
        currentAngle += step;
        ApplyOrbitPosition(currentAngle, 1.0f); 
    }

    IEnumerator WoohooSequence()
    {
        yield return new WaitForSeconds(woohooSpinDuration);

        familyList.Clear();

        if (offspringPrefabs != null && offspringPrefabs.Length > 0)
        {
            int countToSpawn = Random.Range(minOffspring, maxOffspring + 1);

            for (int i = 0; i < countToSpawn; i++)
            {
                GameObject prefab = offspringPrefabs[Random.Range(0, offspringPrefabs.Length)];

                if (prefab != null)
                {
                    Vector3 spawnPos = playerObj.transform.position + offspringBaseOffset;
                    GameObject baby = Instantiate(prefab, spawnPos, Quaternion.identity);

                    OffspringFollow followScript = baby.GetComponent<OffspringFollow>();
                    if (followScript != null)
                    {
                        Vector3 randomVariation = new Vector3(
                            Random.Range(-0.5f, 0.5f) - (i * 0.5f), 
                            Random.Range(-0.2f, 0.5f), 
                            0
                        );
                        followScript.Init(playerObj.transform, randomVariation);
                        familyList.Add(followScript);
                    }
                }
            }
            Debug.Log($"Family assembled! Spawned {countToSpawn} offspring.");
        }

        currentState = State.Family;
        transform.rotation = Quaternion.identity;
    }

    void ApplyOrbitPosition(float angle, float radius)
    {
        float radian = angle * Mathf.Deg2Rad;
        float x = playerObj.transform.position.x + Mathf.Cos(radian) * radius;
        float y = playerObj.transform.position.y + Mathf.Sin(radian) * radius;
        transform.position = new Vector3(x, y, transform.position.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState == State.Idle && other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerObj = other.gameObject;
            if (promptE != null) promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (currentState == State.Idle && promptE != null) promptE.SetActive(false);
        }
    }

    public void StartInteractionFromInteractable(GameObject player)
{
    playerObj = player;
    isPlayerInRange = true;
    StartInteraction();
}

}