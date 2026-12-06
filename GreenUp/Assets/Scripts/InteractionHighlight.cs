using UnityEngine;

/// <summary>
/// Makes an interactive object pulse in brightness so the player can tell
/// which objects can be used. Attach it to a bin, a pipe or a planting spot.
/// </summary>
public class InteractionHighlight : MonoBehaviour
{
    [Header("Highlight Settings")]
    [Tooltip("How fast the object pulses.")]
    [SerializeField] private float pulseSpeed = 2f;

    [Tooltip("Lowest brightness of the pulse (1 = original color).")]
    [SerializeField] private float minBrightness = 0.75f;

    [Tooltip("Highest brightness of the pulse (1 = original color).")]
    [SerializeField] private float maxBrightness = 1f;

    private SpriteRenderer spriteRenderer;

    // Color of the sprite before the pulse starts.
    private Color originalColor;

    // Finds the sprite (on this object or a child) and remembers its color.
    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    // Pulses the sprite color between minBrightness and maxBrightness with a sine wave.
    private void Update()
    {
        if (spriteRenderer == null) return;

        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        float brightness = Mathf.Lerp(
            minBrightness,
            maxBrightness,
            pulse
        );

        spriteRenderer.color = originalColor * brightness;
    }
}
