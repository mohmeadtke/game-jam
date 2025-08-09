using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PatrolMovement : MonoBehaviour
{
    public float moveSpeed = 2f;       // Movement speed
    public float moveDuration = 2f;    // How long to move in each direction

    private Rigidbody2D rb;
    private float timer;
    private int direction = -1; // Start moving left (-1), right is (1)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        timer = moveDuration;
    }

    void Update()
    {
        // Count down timer
        timer -= Time.deltaTime;

        // Move the object
        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        // Flip direction when time is up
        if (timer <= 0f)
        {
            direction *= -1; // Change direction
            Flip();          // Flip sprite horizontally
            timer = moveDuration; // Reset timer
        }
    }

    void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
