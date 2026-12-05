using UnityEngine;

/// <summary>
/// Controls environmental hazard zones that reduce player energy upon contact.
/// Supports both trigger and physical 2D colliders with a damage cooldown to prevent instant defeat.
/// </summary>
public class Hazard : MonoBehaviour
{
    [Header("Hazard Settings")]
    [Tooltip("Amount of energy deducted from the player per hit.")]
    [SerializeField] private int damageAmount = 1;

    [Tooltip("Cooldown time in seconds before the hazard can damage the player again.")]
    [SerializeField] private float damageCooldown = 1.5f;

    private float lastDamageTime = -10f;

    /// <summary>
    /// Detects when the player enters a trigger-based hazard collider.
    /// </summary>
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TryApplyDamage(collision.gameObject);
    }

    /// <summary>
    /// Detects when the player collides with a solid hazard collider.
    /// </summary>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryApplyDamage(collision.gameObject);
    }

    /// <summary>
    /// Validates the Player tag and cooldown before applying damage through GameManager.
    /// </summary>
    private void TryApplyDamage(GameObject target)
    {
        if (!target.CompareTag("Player")) return;
        if (Time.time < lastDamageTime + damageCooldown) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TakeDamage(damageAmount);
            lastDamageTime = Time.time;
        }
        else
        {
            Debug.LogWarning("Hazard: GameManager instance not found in the active scene.");
        }
    }
}
