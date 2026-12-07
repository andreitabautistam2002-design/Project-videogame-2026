using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Dresses the level with scenery and makes the world heal as the sustainability
/// score rises: dead trees and flowers turn into living ones at 25, 50, 75 and 100 percent.
/// It also hands the growth sprites to the tree spot and the valve sprite to the pipe.
/// Add this script to an empty GameObject; the sprites are filled in automatically.
/// </summary>
public class LevelDecorator : MonoBehaviour
{
    /// <summary>Y used to start the ray that finds the ground (below the raised platforms).</summary>
    private const float GroundProbeY = -1.2f;

    /// <summary>One scenery object, optionally changing when the world is restored.</summary>
    [System.Serializable]
    public class DecorEntry
    {
        public string label;
        public Sprite damaged;
        public Sprite restored;
        public float x;
        [Tooltip("Height in world units.")]
        public float height;
        [Tooltip("Sustainability percent that restores it. Use 101 for scenery that never changes.")]
        public float restoreAtPercent;
        [Tooltip("If there is no restored sprite, hide the object when restored.")]
        public bool hideWhenRestored;
        public int sortingOrder;

        [HideInInspector] public string damagedPath;
        [HideInInspector] public string restoredPath;

        public DecorEntry(string label, string damagedPath, string restoredPath, float x,
            float height, float restoreAtPercent, int sortingOrder = 1, bool hide = false)
        {
            this.label = label;
            this.damagedPath = damagedPath;
            this.restoredPath = restoredPath;
            this.x = x;
            this.height = height;
            this.restoreAtPercent = restoreAtPercent;
            this.sortingOrder = sortingOrder;
            hideWhenRestored = hide;
        }
    }

    private const string Art = "Assets/Art/";

    [Header("Scenery")]
    [SerializeField]
    private DecorEntry[] entries =
    {
        new DecorEntry("street lamp", Art + "Streetlamp.png", null, -7.8f, 3.4f, 101f),
        new DecorEntry("dead tree", Art + "DeadTree01.png", Art + "Tree01.png", -6.4f, 3.2f, 25f),
        new DecorEntry("dead flowers", Art + "DeadFlowers.png", Art + "Flowers.png", -0.6f, 0.7f, 25f),
        new DecorEntry("house", Art + "HouseSmall01.png", null, 11.6f, 3.2f, 101f, -5),
        new DecorEntry("warning sign", Art + "Sign01.png", null, 7.9f, 1.4f, 101f),
        new DecorEntry("warning sign", Art + "Sign01.png", null, 13.4f, 1.4f, 101f),
        new DecorEntry("bush", Art + "Bush01.png", null, 17.4f, 0.9f, 101f),
        new DecorEntry("dead tree", Art + "DeadTree01.png", Art + "Tree02.png", 15.6f, 3.2f, 50f),
        new DecorEntry("warning sign", Art + "Sign01.png", null, 21.0f, 1.4f, 101f),
        new DecorEntry("dead flowers", Art + "DeadFlowers.png", Art + "Flowers.png", 21.8f, 0.7f, 50f),
        new DecorEntry("shop", Art + "BuildingShop01.png", null, 25.4f, 3.6f, 101f, -5),
        new DecorEntry("dead tree", Art + "DeadTree01.png", Art + "Tree02.png", 32.5f, 3.2f, 75f),
        new DecorEntry("bush", Art + "Bush02.png", null, 33.8f, 0.9f, 101f),
        new DecorEntry("dead flowers", Art + "DeadFlowers.png", Art + "Flowers.png", 35.2f, 0.7f, 75f),
        new DecorEntry("house", Art + "HouseSmall02.png", null, 40.0f, 3.0f, 101f, -5),
        new DecorEntry("toxic barrel", Art + "HazardToxicBarrel.png", null, 45.8f, 1.1f, 75f, 1, true),
        new DecorEntry("dead tree", Art + "DeadTree01.png", Art + "Tree01.png", 46.6f, 3.2f, 100f)
    };

    [Header("Tree growth and pipe valve")]
    [Tooltip("Sprites the planted sapling goes through: young plant, then tree.")]
    [SerializeField] private Sprite youngPlantSprite;
    [SerializeField] private Sprite grownTreeSprite;
    [SerializeField] private Sprite valveSprite;

    // Scene objects created for each entry, in the same order.
    private SpriteRenderer[] renderers;
    private bool[] restoredFlags;

    private void Start()
    {
        renderers = new SpriteRenderer[entries.Length];
        restoredFlags = new bool[entries.Length];

        for (int i = 0; i < entries.Length; i++)
        {
            renderers[i] = CreateObject(entries[i]);
        }

        TreePlanting tree = FindObjectOfType<TreePlanting>();

        if (tree != null && youngPlantSprite != null && grownTreeSprite != null)
        {
            tree.SetGrowthStages(new[] { youngPlantSprite, grownTreeSprite });
        }

        PipeRepair pipe = FindObjectOfType<PipeRepair>();

        if (pipe != null && valveSprite != null)
        {
            pipe.SetValveSprite(valveSprite);
        }
    }

    // Restores each object once when the score reaches its threshold.
    private void Update()
    {
        if (GameManager.Instance == null || renderers == null)
        {
            return;
        }

        float score = GameManager.Instance.sustainabilityScore;

        for (int i = 0; i < entries.Length; i++)
        {
            if (!restoredFlags[i] && renderers[i] != null && score >= entries[i].restoreAtPercent)
            {
                restoredFlags[i] = true;
                Restore(entries[i], renderers[i]);
            }
        }
    }

    // Creates one scenery object standing on the ground.
    private SpriteRenderer CreateObject(DecorEntry entry)
    {
        if (entry.damaged == null)
        {
            Debug.LogWarning("LevelDecorator: no sprite for " + entry.label + ".");
            return null;
        }

        GameObject obj = new GameObject("Decor_" + entry.label);
        obj.transform.SetParent(transform);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = entry.damaged;
        // Scenery always stays behind the spikes and other hazards (sorting order 0).
        sr.sortingOrder = Mathf.Min(entry.sortingOrder, -1);

        float scale = entry.height / entry.damaged.bounds.size.y;
        obj.transform.localScale = new Vector3(scale, scale, 1f);

        PlaceOnGround(obj.transform, sr, entry.x);
        return sr;
    }

    // Swaps the sprite (or hides the object) and keeps the base on the ground.
    private void Restore(DecorEntry entry, SpriteRenderer sr)
    {
        if (entry.restored != null)
        {
            sr.sprite = entry.restored;
            float scale = entry.height / entry.restored.bounds.size.y;
            sr.transform.localScale = new Vector3(scale, scale, 1f);
            PlaceOnGround(sr.transform, sr, entry.x);
        }
        else if (entry.hideWhenRestored)
        {
            sr.gameObject.SetActive(false);
        }
    }

    // Puts the bottom of the sprite on the ground below the given X.
    private static void PlaceOnGround(Transform t, SpriteRenderer sr, float x)
    {
        t.position = new Vector3(x, 0f, 0f);
        float groundY = FindGroundY(x);
        t.position = new Vector3(x, groundY - sr.bounds.min.y, 0f);
    }

    /// <summary>Returns the height of the ground at the given X (uses the "Ground" layer).</summary>
    public static float FindGroundY(float x)
    {
        RaycastHit2D hit = Physics2D.Raycast(
            new Vector2(x, GroundProbeY), Vector2.down, 10f, LayerMask.GetMask("Ground"));

        return hit.collider != null ? hit.point.y : -1.77f;
    }

#if UNITY_EDITOR
    // Runs in the Editor when the component is added: loads every sprite automatically.
    private void Reset()
    {
        foreach (DecorEntry entry in entries)
        {
            entry.damaged = LoadSprite(entry.damagedPath);
            entry.restored = LoadSprite(entry.restoredPath);
        }

        youngPlantSprite = LoadSprite(Art + "PlantYoung.png");
        grownTreeSprite = LoadSprite(Art + "Tree03.png");
        valveSprite = LoadSprite(Art + "WaterValve.png");
    }

    private static Sprite LoadSprite(string path)
    {
        return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
#endif
}
