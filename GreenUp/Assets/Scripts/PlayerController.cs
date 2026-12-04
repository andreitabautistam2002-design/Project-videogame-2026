
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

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

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private void Start()
    {
        // Initialize required components
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        // Keep the ground state updated
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            0.2f,
            groundLayer
        );

        // Prevent player input during the introduction
        if (!controlsEnabled)
        {
            moveInput = 0f;
            footstepTimer = 0f;

            rb.velocity = new Vector2(0f, rb.velocity.y);

            animator.SetFloat("Speed", 0f);
            animator.SetBool("IsJumping", !isGrounded);

            return;
        }

        // Handle player movement, jumping and footsteps
        HandleMovement();
        HandleJump();
        HandleFootsteps();
    }

    private void HandleMovement()
    {
        // Read horizontal movement input
        moveInput = Input.GetAxis("Horizontal");

        rb.velocity = new Vector2(
            moveInput * moveSpeed,
            rb.velocity.y
        );

        animator.SetFloat(
            "Speed",
            Mathf.Abs(moveInput)
        );
    }

    private void HandleJump()
    {
        animator.SetBool("IsJumping", !isGrounded);

        // Space or W can be used to jump
        bool jumpPressed =
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.W);

        if (jumpPressed && isGrounded)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                jumpForce
            );

            // Play the jump sound effect
            if (audioSource != null && jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }
        }
    }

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
            // Alternate between left and right footstep sounds
            AudioClip footstep = nextFootIsLeft
                ? leftFootstepSound
                : rightFootstepSound;

            if (audioSource != null && footstep != null)
            {
                audioSource.PlayOneShot(footstep, 1.5f);
            }

            nextFootIsLeft = !nextFootIsLeft;
            footstepTimer = footstepInterval;
        }
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;

        if (!enabled)
        {
            moveInput = 0f;
            footstepTimer = 0f;

            if (rb != null)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
            }

            if (animator != null)
            {
                animator.SetFloat("Speed", 0f);
            }
        }
    }
}
