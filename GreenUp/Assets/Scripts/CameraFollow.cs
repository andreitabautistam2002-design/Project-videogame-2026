using UnityEngine;

/// <summary>
/// Makes the camera smoothly follow a target (the player) in a 2D level.
/// Attach this script to the Main Camera and drag the Player into the Target field.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The object the camera follows (usually the Player).")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [Tooltip("How far the camera sits from the target. Keep Z at -10 for a 2D camera.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1.5f, -10f);

    [Tooltip("Higher values make the camera catch up faster.")]
    [SerializeField] private float smoothSpeed = 6f;

    [Header("Vertical Follow")]
    [Tooltip("If off, the camera keeps its starting height and only follows the player sideways.")]
    [SerializeField] private bool followVertical = false;

    // Height the camera had when the scene started; used when vertical follow is off.
    private float fixedY;

    [Header("Horizontal Limits")]
    [Tooltip("Stops the camera from showing the empty area outside the level background.")]
    [SerializeField] private bool useHorizontalLimits = true;

    [Tooltip("Leftmost position the camera can reach.")]
    [SerializeField] private float minX = 0f;

    [Tooltip("Rightmost position the camera can reach.")]
    [SerializeField] private float maxX = 1000f;

    private void Start()
    {
        fixedY = transform.position.y;
    }

    // LateUpdate runs after the player has moved, which avoids camera jitter.
    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + offset;

        if (!followVertical)
        {
            desiredPosition.y = fixedY;
        }

        if (useHorizontalLimits)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
        }

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
