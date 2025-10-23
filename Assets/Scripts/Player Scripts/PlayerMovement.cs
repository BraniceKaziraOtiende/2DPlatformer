using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpPower = 12f;

    [Header("Ground Check Settings")]
    public Transform groundCheck;         // Empty GameObject under player
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if grounded
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Optional: Debug to see if player is grounded
        // Debug.Log("IsGrounded: " + isGrounded);

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            if (anim != null)
                anim.SetBool("Jump", true);
        }

        // Reset jump animation when grounded
        if (isGrounded && anim != null)
        {
            anim.SetBool("Jump", false);
        }
    }

    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal"); // -1 for left, 1 for right, 0 for none
        rb.linearVelocity = new Vector2(h * speed, rb.linearVelocity.y);

        // Animation
        if (anim != null)
            anim.SetInteger("Speed", Mathf.Abs((int)h));

        // Flip sprite
        if (h != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = h > 0 ? 1 : -1;  // Adjust according to your sprite facing
            transform.localScale = scale;
        }
    }

    // Optional: visualize ground check in editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
