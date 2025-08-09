using UnityEngine;

public class Stomper : MonoBehaviour
{
    public Transform stompPosition;  // Where the stomper drops to
    public float stompSpeed = 10f;
    public float returnSpeed = 3f;
    public float waitTime = 1f;

    private Vector3 startPosition;
    private bool playerDetected = false;
    private bool isReturning = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (playerDetected && !isReturning)
        {
            transform.position = Vector3.MoveTowards(transform.position, stompPosition.position, stompSpeed * Time.deltaTime);

            // Reached stomp position
            if (Vector3.Distance(transform.position, stompPosition.position) < 0.01f)
            {
                playerDetected = false;
                Invoke(nameof(StartReturn), waitTime);
            }
        }
        else if (isReturning)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPosition, returnSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, startPosition) < 0.01f)
            {
                isReturning = false;
            }
        }
    }

    private void StartReturn()
    {
        isReturning = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            playerDetected = true;
        }
    }
}
