using UnityEngine;

public class PlayerCrouch : MonoBehaviour
{
    private BoxCollider2D col;
    private SpriteRenderer spriteRenderer;

    [Header("Sprites")]
    public Sprite normalSprite;
    public Sprite crouchSprite;

    private Animator animator; // ✅ Added Animator reference
    private Vector2 normalSize;
    private Vector2 crouchSize;
    private Vector2 normalOffset;
    private Vector2 crouchOffset;

    public float crouchHeightFactor = 0.5f;
    public KeyCode crouchKey = KeyCode.C;

    void Start()
    {
        animator = GetComponent<Animator>(); // ✅ Get the Animator component

        col = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Store normal collider values
        normalSize = col.size;
        normalOffset = col.offset;

        // Define crouch size and offset
        crouchSize = new Vector2(normalSize.x, normalSize.y * crouchHeightFactor);
        float offsetDifference = (normalSize.y - crouchSize.y) / 2f;
        crouchOffset = new Vector2(normalOffset.x, normalOffset.y - offsetDifference);

        // Start with normal sprite
        spriteRenderer.sprite = normalSprite;
    }

    void Update()
    {

        if (Input.GetKey(crouchKey))
        {
            // Animation: set crouching to true
            animator.SetBool("isCroshing", true);

            // Collider change
            col.size = crouchSize;
            col.offset = crouchOffset;

            // Sprite change
            //spriteRenderer.sprite = crouchSprite;
        }
        else
        {
            // Animation: set crouching to false
            animator.SetBool("isCroshing", false);

            col.size = normalSize;
            col.offset = normalOffset;

            //spriteRenderer.sprite = normalSprite;
        }
    }
}
