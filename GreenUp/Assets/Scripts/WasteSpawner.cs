using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Places pieces of waste on the ground when the level starts.
/// Add this script to an empty GameObject; the sprites are filled in automatically.
/// Each item lands on the "Ground" layer, so it never floats or sinks.
/// </summary>
public class WasteSpawner : MonoBehaviour
{
    /// <summary>One piece of waste: what it is, where it lies and which bin accepts it.</summary>
    [System.Serializable]
    public class WasteEntry
    {
        public string itemName;
        [Tooltip("Plastic = white recyclable bin (plastic, paper, glass). Organic = green bin. Sapling = to be planted. Water = to water the sapling.")]
        public string wasteType;
        [Tooltip("Horizontal position in the level.")]
        public float xPosition;
        public Sprite sprite;

        public WasteEntry(string itemName, string wasteType, float xPosition)
        {
            this.itemName = itemName;
            this.wasteType = wasteType;
            this.xPosition = xPosition;
        }
    }

    [Header("Waste on the street")]
    [SerializeField]
    private WasteEntry[] items =
    {
        new WasteEntry("plastic bottle", "Plastic", 1.8f),
        new WasteEntry("banana peel", "Organic", 3.2f),
        new WasteEntry("glass bottle", "Plastic", 11.5f),
        new WasteEntry("fish bone", "Organic", 12.8f),
        new WasteEntry("cardboard box", "Plastic", 16.5f),
        new WasteEntry("plastic cup", "Plastic", 18.2f),
        new WasteEntry("sapling", "Sapling", 19.6f),
        new WasteEntry("water", "Water", 25.2f)
    };

    [Header("Appearance")]
    [Tooltip("Height of every item in world units.")]
    [SerializeField] private float itemHeight = 0.8f;

    [Tooltip("Radius of the area where the player can pick the item up.")]
    [SerializeField] private float pickupRadius = 0.7f;

    private void Start()
    {
                foreach (WasteEntry entry in items)
        {
            // Water comes from a tap (the valve image). What the player carries is a water drop
            // drawn by code, because there is no drop image in the art folder.
            Sprite carried = null;

            if (entry.wasteType == "Water")
            {
                carried = CreateDropSprite();

                if (entry.sprite == null)
                {
                    entry.sprite = carried;
                }
            }

            if (entry.sprite == null)
            {
                Debug.LogWarning("WasteSpawner: no sprite for " + entry.itemName + ".");
                continue;
            }

            Spawn(entry, carried);
        }
    }

    // Draws a shaded blue water drop with a dark outline and turns it into a sprite.
    private static Sprite CreateDropSprite()
    {
        const int size = 128;
        bool[] inside = new bool[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - 64f;
                float dy = y - 44f;
                bool inCircle = dx * dx + dy * dy <= 36f * 36f;
                bool inTip = y > 44 && y < 116 && Mathf.Abs(dx) <= 36f * (116f - y) / 72f;
                inside[y * size + x] = inCircle || inTip;
            }
        }

        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color outline = new Color32(0, 40, 110, 255);
        Color bottom = new Color32(0, 80, 180, 255);
        Color top = new Color32(60, 160, 240, 255);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (!inside[y * size + x])
                {
                    texture.SetPixel(x, y, clear);
                    continue;
                }

                // Border: a pixel is outline if a pixel 4 steps away is outside the drop.
                bool edge = x < 4 || y < 4 || x >= size - 4 || y >= size - 4
                    || !inside[y * size + (x - 4)] || !inside[y * size + (x + 4)]
                    || !inside[(y - 4) * size + x] || !inside[(y + 4) * size + x];

                // Soft shine near the upper left of the round part.
                float hx = x - 50f;
                float hy = y - 54f;
                bool shine = hx * hx + hy * hy <= 10f * 10f;

                Color fill = Color.Lerp(bottom, top, y / (float)size);
                texture.SetPixel(x, y, edge ? outline : (shine ? new Color(0.85f, 0.95f, 1f, 1f) : fill));
            }
        }

        texture.Apply();
        texture.filterMode = FilterMode.Bilinear;
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 128f);
    }

    // Creates one waste object standing on the ground.
    private void Spawn(WasteEntry entry, Sprite carried)
    {
        GameObject item = new GameObject("Waste_" + entry.itemName);
        item.transform.SetParent(transform);

        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sprite = entry.sprite;
        sr.sortingOrder = 5;

        // The tap is tinted light blue so it is not confused with the pipe valve.
        if (carried != null && entry.sprite != carried)
        {
            sr.color = new Color(0.7f, 0.85f, 1f);
        }

        // Scale the sprite so every item has the same height, whatever the image size.
        // The water drop is drawn a little bigger so it is easy to find.
        float height = entry.wasteType == "Water" ? itemHeight * 1.5f : itemHeight;
        float scale = height / entry.sprite.bounds.size.y;
        item.transform.localScale = new Vector3(scale, scale, 1f);

        // Rest the item on the ground below the chosen X.
        item.transform.position = new Vector3(entry.xPosition, 0f, 0f);
        float groundY = LevelDecorator.FindGroundY(entry.xPosition);
        item.transform.position = new Vector3(
            entry.xPosition, groundY - sr.bounds.min.y + 0.03f, 0f);

        // Trigger area: the player's interaction script detects it when close.
        CircleCollider2D trigger = item.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = pickupRadius / scale;

        item.AddComponent<WastePickup>().Setup(
            entry.itemName, entry.wasteType, entry.sprite, carried, carried != null);
    }

#if UNITY_EDITOR
    // Runs in the Editor when the component is added: loads the sprites automatically.
    private void Reset()
    {
        string[] paths =
        {
            "Assets/Art/TrashPlastic01.png",
            "Assets/Art/TrashOrganic01.png",
            "Assets/Art/TrashGlassBottle.png",
            "Assets/Art/TrashOrganic02.png",
            "Assets/Art/TrashPaper02.png",
            "Assets/Art/TrashPlastic02.png",
            "Assets/Art/PlantPot01.png",
            "Assets/Art/WaterValve.png"
        };

        for (int i = 0; i < items.Length && i < paths.Length; i++)
        {
            items[i].sprite = AssetDatabase.LoadAssetAtPath<Sprite>(paths[i]);
        }
    }
#endif
}
