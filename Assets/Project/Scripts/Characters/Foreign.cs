using UnityEngine;
using System.Collections;

public class Foreign : MonoBehaviour
{
    [Header("Setup")]
    public GameObject promptE; 

    [Header("Jump Settings")]
    public float jumpHeight = 1.0f;   
    public float jumpSpeed = 5.0f;    

    [Header("Spin Settings")]
    public float spinDuration = 1.5f; 
    public float spinSpeed = 360f;
    public float spinRadiusMultiplier = 2f;

    private bool isPlayerInRange = false;
    private bool isInteracting = false;
    private GameObject playerObj;

    void Start()
    {
        if (promptE != null) promptE.SetActive(false);
    }

    void Update()
    {
        if (isPlayerInRange && !isInteracting && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(PerformGreeting());
        }
    }

    IEnumerator PerformGreeting()
    {
        isInteracting = true;
        if (promptE != null) promptE.SetActive(false);

        Rigidbody2D playerRb = playerObj.GetComponent<Rigidbody2D>();
        Rigidbody2D myRb = GetComponent<Rigidbody2D>();
        
        if (playerRb) 
        {
            playerRb.linearVelocity = Vector2.zero; 
            playerRb.bodyType = RigidbodyType2D.Kinematic;
        }
        if (myRb) 
        {
            myRb.linearVelocity = Vector2.zero;
            myRb.bodyType = RigidbodyType2D.Kinematic;
        }

//posicoes iniciais
        Vector3 playerStartPos = playerObj.transform.position;
        Vector3 myStartPos = transform.position;

//saltinho
        for (int i = 0; i < 2; i++)
        {
            yield return StartCoroutine(DoSimultaneousJump(playerObj.transform, transform));
        }

        yield return new WaitForSeconds(0.1f);

//rodar
        float timer = 0f;
        float currentAngle = 0f;
        Vector3 centerPoint = (playerObj.transform.position + transform.position) / 2f;
        float actualRadius = (Vector3.Distance(playerObj.transform.position, transform.position) / 2f) 
                         * spinRadiusMultiplier;
        
        while (timer < spinDuration)
        {
            timer += Time.deltaTime;
            currentAngle += spinSpeed * Time.deltaTime;

            float radian = currentAngle * Mathf.Deg2Rad;

            float x1 = centerPoint.x + Mathf.Cos(radian) * actualRadius;
            float y1 = centerPoint.y + Mathf.Sin(radian) * actualRadius;
            transform.position = new Vector3(x1, y1, transform.position.z);

            float x2 = centerPoint.x + Mathf.Cos(radian + Mathf.PI) * actualRadius;
            float y2 = centerPoint.y + Mathf.Sin(radian + Mathf.PI) * actualRadius;
            playerObj.transform.position = new Vector3(x2, y2, playerObj.transform.position.z);

            yield return null;
        }

        playerObj.transform.position = playerStartPos;
        transform.position = myStartPos;

//saltinho final
        yield return StartCoroutine(DoSimultaneousJump(playerObj.transform, transform));

//voltar posicoes iniciais
        playerObj.transform.position = playerStartPos;
        transform.position = myStartPos;

        if (playerRb) 
        {
            playerRb.bodyType = RigidbodyType2D.Dynamic;
            playerRb.linearVelocity = Vector2.zero; 
        }
        if (myRb) myRb.bodyType = RigidbodyType2D.Dynamic; 

        isInteracting = false;
        
        if (isPlayerInRange && promptE != null) promptE.SetActive(true);
    }

    IEnumerator DoSimultaneousJump(Transform t1, Transform t2)
    {
        Vector3 p1Start = t1.position;
        Vector3 p2Start = t2.position;

        float jumpProgress = 0f;
        
        while (jumpProgress < Mathf.PI)
        {
            jumpProgress += Time.deltaTime * jumpSpeed;
            float heightOffset = Mathf.Sin(jumpProgress) * jumpHeight;
            if (heightOffset < 0) heightOffset = 0;

            t1.position = new Vector3(p1Start.x, p1Start.y + heightOffset, p1Start.z);
            t2.position = new Vector3(p2Start.x, p2Start.y + heightOffset, p2Start.z);

            yield return null;
        }

        t1.position = p1Start;
        t2.position = p2Start;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerObj = other.gameObject;
            if (promptE != null) promptE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isInteracting)
        {
            isPlayerInRange = false;
            if (promptE != null) promptE.SetActive(false);
        }
    }
}