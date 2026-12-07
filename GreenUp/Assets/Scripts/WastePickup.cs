using UnityEngine;

/// <summary>
/// A piece of waste lying on the street. The player picks it up with the interact key
/// (see <see cref="PlayerInteraction"/>) and must carry it to the matching bin.
/// Created at runtime by <see cref="WasteSpawner"/>.
/// </summary>
public class WastePickup : MonoBehaviour
{
    /// <summary>Readable name used in messages, for example "plastic bottle".</summary>
    public string ItemName { get; private set; }

    /// <summary>
    /// Bin type that accepts this waste. "Plastic" means the white recyclable bin
    /// (plastic, paper, glass); "Organic" means the green organic bin.
    /// </summary>
    public string WasteType { get; private set; }

    /// <summary>Sprite shown above the player while the item is carried.</summary>
    public Sprite ItemSprite { get; private set; }

    private float startY;

    /// <summary>Sprite shown above the player when it differs from the object itself (the water tap).</summary>
    public Sprite CarriedSprite { get; private set; }

    /// <summary>True for a source that never runs out, like a water tap.</summary>
    public bool Reusable { get; private set; }

    /// <summary>Sets the item data right after the object is created.</summary>
    public void Setup(string itemName, string wasteType, Sprite sprite,
        Sprite carriedSprite = null, bool reusable = false)
    {
        ItemName = itemName;
        WasteType = wasteType;
        ItemSprite = sprite;
        CarriedSprite = carriedSprite;
        Reusable = reusable;
    }

    /// <summary>Puts the item back on the ground at a new position (after the player drops it).</summary>
    public void PlaceAt(Vector3 position)
    {
        transform.position = position;
        startY = position.y;
    }

    private void Start()
    {
        startY = transform.position.y;
    }

    // Slow, small up-and-down movement (about 0.5 Hz) so the item is easy to notice.
    // It stays far below the 3 flashes per second limit of WCAG 2.3.1.
    private void Update()
    {
        Vector3 position = transform.position;
        position.y = startY + Mathf.Sin(Time.time * 3f) * 0.06f;
        transform.position = position;
    }
}
