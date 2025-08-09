using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LeftRightMovement2D : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    [Header("Dodge Settings")]
    public float dodgeForce = 70f;       // Speed of dodge
    public float dodgeCooldown = 1f;     // Cooldown in seconds
    private bool canDodge = true;        // Whether dodge is available
    private bool isDodging = false;      // If currently in dodge

    private Rigidbody2D rb;
    private Animator animator; // ✅ Animator reference
    private bool isGrounded = true;
    private float move; // store horizontal input
    private bool facingRight = true; // ✅ To track player direction

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Get horizontal movement
        move = Input.GetAxis("Horizontal");

        // ✅ Update Animator "isMoving" based on player movement
        animator.SetBool("isMoving", Mathf.Abs(move) > 0.01f);

        // Flip character based on movement
        if (move > 0 && !facingRight)
        {
            Flip();
        }
        else if (move < 0 && facingRight)
        {
            Flip();
        }

        // Normal movement only if not dodging
        if (!isDodging)
        {
            rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);
        }

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

        // Dodge
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDodge)
        {
            Dodge();
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1; // Reverse the X scale
        transform.localScale = scale;
    }

    void Dodge()
    {
        float dodgeDirection = (move != 0) ? Mathf.Sign(move) : (facingRight ? 1f : -1f);

        // Instant velocity change for snappy dodge
        rb.linearVelocity = new Vector2(dodgeDirection * dodgeForce, rb.linearVelocity.y);

        isDodging = true;
        Invoke(nameof(StopDodge), 0.2f); // Dodge lasts 0.2 seconds

        canDodge = false;
        Invoke(nameof(ResetDodge), dodgeCooldown);
    }

    void StopDodge()
    {
        isDodging = false;
    }

    void ResetDodge()
    {
        canDodge = true;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
