using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem; 
using System;
using System.Collections; 

public class IntroManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject logoGroup;      
    public GameObject mashIcon;       
    public Button playButton;
    public GameObject initial;
    public Button exitButton;

    [Header("Game Elements")]
    public GameObject parentBlobs; 
    public GameObject blobPrefab;     
    public Transform spawnPoint;      
    public LevelGenerator levelGenerator; 

    [Header("Settings")]
    public int pressesRequired = 8;
    public float birthDelay = 2.0f; 
    public float growthDuration = 1.5f; 
    
    private int pressCount = 0;
    private bool isMashing = false;

    [Header("Target")]
    [SerializeField] PlayerMovement playerMovement;
    public Transform player; 

    [Tooltip("The size the player should grow to (e.g., 0.5, 0.5, 1)")]
    public Vector3 playerTargetScale = new Vector3(0.5f, 0.5f, 1f); 

    private Vector3 originalButtonScale;
    private bool finishedBirthSequence = false;
    private bool waitingForSpawn = false; 
    private bool isInteracting = false;

    public event EventHandler OnPlayerInteracted;

    void Start()
    {
        if(logoGroup) logoGroup.SetActive(true);
        if(mashIcon) mashIcon.SetActive(false);
        if (initial) initial.SetActive(false);

        if(parentBlobs) parentBlobs.SetActive(false); 

        if (playButton) playButton.onClick.AddListener(OnPlayClicked);
        if (exitButton) exitButton.gameObject.SetActive(true);
        if (exitButton) exitButton.onClick.AddListener(OnExitClicked);

        // jogador começa desativado
        if (player != null)
        {   
            player.gameObject.SetActive(false);
        }

        if(playerMovement != null) {
            playerMovement.OnPlayerReachedInteractable += OnPlayerReachedInteractable;
            playerMovement.OnPlayerLeftInteractable += OnPlayerLeftInteractable;
            playerMovement.OnFirstLanding += OnPlayerLanded;
        }

        if(mashIcon) originalButtonScale = mashIcon.transform.localScale;
    }

    private void OnDestroy() {
        if(playerMovement != null) {
            playerMovement.OnPlayerReachedInteractable -= OnPlayerReachedInteractable;
            playerMovement.OnPlayerLeftInteractable -= OnPlayerLeftInteractable;
            playerMovement.OnFirstLanding -= OnPlayerLanded;
        }
    }

    private void OnPlayerLanded()
    {
        Debug.Log("Player landed. Showing Parents.");
        if(parentBlobs) parentBlobs.SetActive(true);
    }

    private void OnPlayerReachedInteractable(object sender, EventArgs args) {
        isMashing = true;
        isInteracting = true;
    }

    private void OnPlayerLeftInteractable(object sender, EventArgs args) {
        isMashing = false;
        isInteracting = false;
    }

    void OnPlayClicked()
    {
        if(logoGroup) logoGroup.SetActive(false);
        if(mashIcon) mashIcon.SetActive(true);
        if (initial) initial.SetActive(true); 
        if (exitButton) exitButton.gameObject.SetActive(false); // ← NEW
        isMashing = true;
    }

    void OnExitClicked()
    {
        Debug.Log("Exit button pressed. Quitting game.");

        Application.Quit();

    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif
    }


   void Update()
    {
        if (isMashing) 
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                PressE(); 
            }
        }

        if (mashIcon != null && mashIcon.activeSelf)
        {
            mashIcon.transform.localScale = Vector3.Lerp(
                mashIcon.transform.localScale, 
                originalButtonScale, 
                Time.deltaTime * 15f 
            );
        }
    }

    void PressE()
    {
        pressCount++;

        if (mashIcon != null)
        {
            mashIcon.transform.localScale = originalButtonScale * 1.3f;
        }

        if (pressCount >= pressesRequired && !finishedBirthSequence && !waitingForSpawn)
        {
            if (levelGenerator) levelGenerator.StartGeneration();
            ResetMashButton();
            StartCoroutine(BirthDelayRoutine());
        }

        if (pressCount >= pressesRequired && finishedBirthSequence) 
        { 
            if (isInteracting) 
            {
                playerMovement.InteractWithCurrentObject();
                OnPlayerInteracted?.Invoke(this, EventArgs.Empty); 
                ResetMashButton();
            }
        }
    }

   IEnumerator BirthDelayRoutine()
    {
        waitingForSpawn = true; 
        
        yield return new WaitForSeconds(birthDelay);

        if (player != null)
        {
            if (spawnPoint != null) player.position = spawnPoint.position;
            player.GetComponent<TrailHandler>()?.ResetTrail();
            player.gameObject.SetActive(true);
            player.localScale = playerTargetScale; 
        }
        
        finishedBirthSequence = true;
        pressesRequired = 1; 
        waitingForSpawn = false; 
    }

    private void ResetMashButton() {
        pressCount = 0;
        if(mashIcon) mashIcon.transform.localScale = originalButtonScale;

        isMashing = false;
        if(mashIcon) mashIcon.SetActive(false);
        if (initial) initial.SetActive(false);
    }
}