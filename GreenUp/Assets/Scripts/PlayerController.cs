using UnityEngine;

/// <summary>
/// Handles 2D movement, jumping, animation parameters and sound effects for the player.
/// Movement can be locked with <see cref="SetControlsEnabled"/> (used by the introduction
/// panel). Jump keys can be changed in the Inspector for accessibility.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Horizontal movement speed in units per second.")]
    [SerializeField] private float moveSpeed = 6f;

    [Tooltip("Vertical speed applied when jumping. The level scene uses 9, enough to reach every platform.")]
    [SerializeField] private float jumpForce = 11.5f;

    [Header("Movement Keys (can be remapped)")]
    [SerializeField] private KeyCode moveLeftKey = KeyCode.A;
    [SerializeField] private KeyCode alternativeMoveLeftKey = KeyCode.LeftArrow;
    [SerializeField] private KeyCode moveRightKey = KeyCode.D;
    [SerializeField] private KeyCode alternativeMoveRightKey = KeyCode.RightArrow;

    [Header("Jump Keys (can be remapped)")]
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode alternativeJumpKey = KeyCode.W;
    [SerializeField] private KeyCode secondAlternativeJumpKey = KeyCode.UpArrow;

    [Header("Ground Detection")]
    [Tooltip("Transform placed at the player's feet to check for ground contact.")]
    [SerializeField] private Transform groundCheck;

    [Tooltip("Radius of the circle used to detect the ground.")]
    [SerializeField] private float groundCheckRadius = 0.25f;

    [Tooltip("Layers that count as walkable ground (floor and platforms).")]
    [SerializeField] private LayerMask groundLayer;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip leftFootstepSound;
    [SerializeField] private AudioClip rightFootstepSound;
    [SerializeField] private float footstepInterval = 0.20f;

    private Rigidbody2D rb;
    private Animator animator;
    private bool isGrounded;
    private float moveInput;
    private float footstepTimer;
    private bool nextFootIsLeft = true;
    private bool controlsEnabled = true;

    /// <summary>Caches components so they are ready before any other script calls this one.</summary>
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    /// <summary>Warns in the Console if the ground check is missing, since jumping would not work.</summary>
    private void Start()
    {
        if (groundCheck == null)
        {
            Debug.LogError("PlayerController: GroundCheck is not assigned in the Inspector, the player cannot jump.");
        }
    }

    private void Update()
    {
        UpdateGroundState();

        // While controls are locked (for example during the intro) the player stays still.
        if (!controlsEnabled)
        {
            StopMovement();
            SetAnimatorJumping(!isGrounded);
            return;
        }

        HandleMovement();
        HandleJump();
        HandleFootsteps();
    }

    /// <summary>Checks whether the player's feet are touching a ground layer.</summary>
    private void UpdateGroundState()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    /// <summary>Moves the player with the configured left/right keys (A/D and arrows by default) and flips the sprite.</summary>
    private void HandleMovement()
    {
        // Movement keys come from the Inspector so they can be remapped.
        bool leftPressed = Input.GetKey(moveLeftKey) || Input.GetKey(alternativeMoveLeftKey);
        bool rightPressed = Input.GetKey(moveRightKey) || Input.GetKey(alternativeMoveRightKey);

        moveInput = 0f;

        if (rightPressed && !leftPressed)
        {
            moveInput = 1f;
        }
        else if (leftPressed && !rightPressed)
        {
            moveInput = -1f;
        }

        // Rigidbody2D.velocity is used because the project runs on Unity 2022.3.
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        SetAnimatorSpeed(Mathf.Abs(moveInput));

        if (moveInput > 0.01f)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (moveInput < -0.01f)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    /// <summary>Makes the player jump when grounded and a jump key is pressed.</summary>
    private void HandleJump()
    {
        SetAnimatorJumping(!isGrounded);

        bool jumpPressed =
            Input.GetKeyDown(jumpKey) ||
            Input.GetKeyDown(alternativeJumpKey) ||
            Input.GetKeyDown(secondAlternativeJumpKey);

        if (jumpPressed && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

    /// <summary>Plays alternating left and right footstep sounds while walking on the ground.</summary>
    private void HandleFootsteps()
    {
        if (!isGrounded || Mathf.Abs(moveInput) < 0.1f)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;

        if (footstepTimer <= 0f)
        {
            AudioClip footstep = nextFootIsLeft ? leftFootstepSound : rightFootstepSound;

            if (audioSource != null && footstep != null)
            {
                audioSource.PlayOneShot(footstep, 1.5f);
            }

            nextFootIsLeft = !nextFootIsLeft;
            footstepTimer = footstepInterval;
        }
    }

    /// <summary>
    /// Locks or unlocks player input. When locked, the player stops moving.
    /// </summary>
    /// <param name="enabled">True to allow movement, false to freeze the player.</param>
    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;

        if (!enabled)
        {
            StopMovement();
        }
    }

    // Stops horizontal movement and resets walking feedback.
    private void StopMovement()
    {
        moveInput = 0f;
        footstepTimer = 0f;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        SetAnimatorSpeed(0f);
    }

    // The two helpers below avoid errors when the player has no Animator.
    private void SetAnimatorSpeed(float speed)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", speed);
        }
    }

    private void SetAnimatorJumping(bool isJumping)
    {
        if (animator != null)
        {
            animator.SetBool("IsJumping", isJumping);
        }
    }

    /// <summary>Draws the ground detection circle in the Scene view when the player is selected.</summary>
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
