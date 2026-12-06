using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Moves a platform back and forth between two points and carries any rigidbody
/// standing on top of it, so the player rides the platform instead of sliding off.
/// The platform object must be on the same layer as the ground (see PlayerController).
/// </summary>
public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("First end point of the path.")]
    public Transform pointA;

    [Tooltip("Second end point of the path.")]
    public Transform pointB;

    [Tooltip("Platform speed in units per second.")]
    public float speed = 2f;

    private Transform target;
    private Rigidbody2D body;
    private Vector2 lastPosition;

    // Bodies currently standing on the platform.
    private readonly HashSet<Rigidbody2D> riders = new HashSet<Rigidbody2D>();

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        if (body == null)
        {
            body = gameObject.AddComponent<Rigidbody2D>();
        }

        // Kinematic: moved by code, not by gravity, so it never falls.
        body.bodyType = RigidbodyType2D.Kinematic;
        body.useFullKinematicContacts = true;
    }

    private void Start()
    {
        target = pointB;
        lastPosition = body.position;
    }

    private void FixedUpdate()
    {
        if (pointA == null || pointB == null)
        {
            return;
        }

        Vector2 newPosition = Vector2.MoveTowards(
            body.position,
            target.position,
            speed * Time.fixedDeltaTime
        );

        body.MovePosition(newPosition);

        // Carry everything standing on the platform by the same amount.
        Vector2 delta = newPosition - lastPosition;

        foreach (Rigidbody2D rider in riders)
        {
            if (rider != null)
            {
                rider.position += delta;
            }
        }

        lastPosition = newPosition;

        if (Vector2.Distance(newPosition, target.position) < 0.05f)
        {
            target = target == pointB ? pointA : pointB;
        }
    }

    // A body counts as a rider only if it touches the top surface of the platform.
    private void OnCollisionStay2D(Collision2D collision)
    {
        Rigidbody2D other = collision.rigidbody;

        if (other == null || other == body)
        {
            return;
        }

        bool standingOnTop = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // The contact normal points from the platform toward the other body.
            if (contact.normal.y < -0.5f)
            {
                standingOnTop = true;
                break;
            }
        }

        if (standingOnTop)
        {
            riders.Add(other);
        }
        else
        {
            riders.Remove(other);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody != null)
        {
            riders.Remove(collision.rigidbody);
        }
    }
}
