using UnityEngine;

public class InteractionHighlight : MonoBehaviour
{
    [Header("Highlight Settings")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minBrightness = 0.75f;
    [SerializeField] private float maxBrightness = 1f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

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
