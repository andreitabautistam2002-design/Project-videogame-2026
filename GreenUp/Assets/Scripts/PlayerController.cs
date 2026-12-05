using UnityEngine;

/// <summary>
/// Manages 2D horizontal movement and accessible jump mechanics for the player character.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Horizontal movement speed in units per second.")]
    [SerializeField] private float moveSpeed = 6f;

    [Tooltip("Vertical impulse force applied when jumping. Set to 11+ to reach elevated platforms.")]
    [SerializeField] private float jumpForce = 11.5f;

    [Header("Ground Detection")]
    [Tooltip("Transform positioned at the player's feet to verify ground contact.")]
    [SerializeField] private Transform groundCheck;

    [Tooltip("Radius of the ground overlap detection circle.")]
    [SerializeField] private float groundCheckRadius = 0.25f;

    [Tooltip("LayerMask defining walkable ground and platform surfaces.")]
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;

    /// <summary>
    /// Initializes the Rigidbody2D reference and validates required Inspector assignments.
    /// </summary>
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (groundCheck == null)
        {
            Debug.LogError("PlayerController: GroundCheck Transform is not assigned in the Inspector.");
        }
    }

    /// <summary>
    /// Processes player movement and jump input every frame.
    /// </summary>
    private void Update()
    {
        HandleMovement();
        HandleJump();
    }

    /// <summary>
    /// Moves the player horizontally using A/D or Left/Right arrow keys.
    /// </summary>
    private void HandleMovement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // Flip sprite direction based on horizontal input
        if (moveInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (moveInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    /// <summary>
    /// Executes a jump when grounded using accessible alternative keys (Space or W).
    /// </summary>
    private void HandleJump()
    {
        if (groundCheck == null) return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        bool jumpPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    /// <summary>
    /// Visualizes the ground detection radius in the Unity Scene editor.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
