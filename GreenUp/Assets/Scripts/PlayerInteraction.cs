using UnityEngine;
using TMPro;

/// <summary>
/// Lets the player pick up waste, carry it to the matching bin, repair pipes and plant
/// trees by pressing the interact key (E or Enter by default, remappable in the Inspector),
/// and shows feedback messages on screen.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    private WasteBin nearbyWasteBin;
    private WastePickup nearbyPickup;

    // Waste currently carried by the player (null when the hands are empty).
    private WastePickup carriedWaste;
    private SpriteRenderer carriedIcon;
    private int itemsSorted;
    private PipeRepair nearbyPipe;
    private TreePlanting nearbyTree;

    [Header("Interaction Keys (can be remapped)")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode alternativeInteractKey = KeyCode.Return;

    [Header("Carrying")]
    [Tooltip("Key that drops the item the player is carrying.")]
    [SerializeField] private KeyCode dropKey = KeyCode.Q;

    [Header("UI Feedback")]
    [SerializeField] private TMP_Text feedbackText;

    // Message colors. Dark tones keep a contrast of at least 4.5:1 on the sky (WCAG 2.2 AA).
    private readonly Color32 plasticColor = new Color32(30, 30, 30, 255);
    private readonly Color32 organicColor = new Color32(0, 60, 20, 255);
    private readonly Color32 treeColor = new Color32(0, 60, 20, 255);
    private readonly Color32 pipeColor = new Color32(0, 50, 56, 255);
    private readonly Color32 errorColor = new Color32(110, 0, 0, 255);

    private void Start()
    {
        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    private void Update()
    {
        bool interactionPressed =
            Input.GetKeyDown(interactKey)
            || Input.GetKeyDown(alternativeInteractKey);

        // Q drops whatever the player is carrying, so the hands are never stuck.
        if (Input.GetKeyDown(dropKey) && carriedWaste != null)
        {
            DropItemOnGround();
        }

        // Waste: pick it up from the street, then deposit it in the matching bin.
        if (interactionPressed)
        {
            if (nearbyWasteBin != null && carriedWaste != null)
            {
                DepositCarriedWaste();
            }
            else if (nearbyPickup != null && carriedWaste == null)
            {
                PickUpWaste(nearbyPickup);
            }
            else if (nearbyPickup != null && carriedWaste != null)
            {
                ShowFeedback(
                    "Your hands are full. Press Q to drop the " + carriedWaste.ItemName + " first.",
                    errorColor
                );
            }
            else if (nearbyWasteBin != null)
            {
                ShowFeedback(
                    "You are not carrying any waste. Pick up trash from the street first.",
                    errorColor
                );
            }
        }

        // Pipe repair: keys 1, 2 and 3 choose the action, and the order matters.
        if (nearbyPipe != null)
        {
            if (nearbyPipe.IsRepaired)
            {
                if (interactionPressed)
                {
                    ShowFeedback("The leak is already repaired!", pipeColor);
                }
            }
            else
            {
                int choice = ReadRepairKey();

                if (choice > 0)
                {
                    bool stepCompleted = nearbyPipe.ExecuteRepairStep(choice);

                    if (HasGameEnded())
                    {
                        return;
                    }

                    if (stepCompleted)
                    {
                        if (choice == 3)
                        {
                            AddPoints(30);
                        }

                        ShowFeedback(RepairStepMessage(choice), pipeColor);
                    }
                    else
                    {
                        ShowFeedback(
                            "Wrong order! First close the valve, then patch the pipe, then open the valve. Start again with 1.",
                            errorColor
                        );
                    }
                }
                else if (interactionPressed)
                {
                    ShowFeedback(RepairInstructions, pipeColor);
                }
            }
        }

        // Tree: plant a sapling carried from the plant pot, then water it with a water drop.
        if (nearbyTree != null && interactionPressed)
        {
            string carried = carriedWaste != null ? carriedWaste.WasteType : "";

            if (nearbyTree.IsWatered)
            {
                ShowFeedback("A tree is already growing here!", treeColor);
            }
            else if (!nearbyTree.IsPlanted)
            {
                if (carried == "Sapling")
                {
                    nearbyTree.TryPlantTree("Urban Tree", "Urban Soil");
                    AddPoints(20);
                    DropCarriedItem();
                    ShowFeedback("Sapling planted! +20 points. Now it needs water: find the water drop.", treeColor);
                }
                else
                {
                    ShowFeedback("You need a sapling. Pick up the plant pot first.", errorColor);
                }
            }
            else if (carried == "Water")
            {
                nearbyTree.TryWater();
                AddPoints(30);
                DropCarriedItem();

                if (!HasGameEnded())
                {
                    ShowFeedback("Sapling watered! +30 points. Watch it grow.", treeColor);
                }
            }
            else
            {
                ShowFeedback("The sapling needs water. Pick up the water drop first.", errorColor);
            }
        }
    }

    // Drops the carried item at the player's feet. A water tap never leaves its place.
    private void DropItemOnGround()
    {
        WastePickup item = carriedWaste;
        DropCarriedItem();

        if (!item.Reusable)
        {
            float x = transform.position.x;
            SpriteRenderer itemRenderer = item.GetComponent<SpriteRenderer>();

            item.transform.position = new Vector3(x, 0f, 0f);
            float y = LevelDecorator.FindGroundY(x) - itemRenderer.bounds.min.y + 0.03f;
            item.PlaceAt(new Vector3(x, y, 0f));
            item.gameObject.SetActive(true);
        }

        ShowFeedback("Dropped the " + item.ItemName + ".", plasticColor);
    }

    // Empties the hands after the carried item was used.
    private void DropCarriedItem()
    {
        carriedWaste = null;

        if (carriedIcon != null)
        {
            carriedIcon.gameObject.SetActive(false);
        }
    }

    private const string RepairInstructions =
        "Leak found! Press 1 to close the valve, 2 to patch the pipe, 3 to open the valve.";

    // Returns 1, 2 or 3 when the matching number key was pressed this frame, otherwise 0.
    private int ReadRepairKey()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) return 1;
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) return 2;
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) return 3;
        return 0;
    }

    private string RepairStepMessage(int step)
    {
        switch (step)
        {
            case 1: return "Valve closed. The water stopped. Now patch the pipe with 2.";
            case 2: return "Pipe patched. Now open the valve with 3.";
            default: return "Valve open. Leak fully repaired and water saved! +30 points.";
        }
    }

    // Adds points through the GameManager, if there is one.
    private void AddPoints(int amount)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddPoints(amount);
        }
    }

    // Takes the item from the street and shows it above the player.
    private void PickUpWaste(WastePickup pickup)
    {
        carriedWaste = pickup;

        // A water tap never runs out, so it stays in the level; other items are removed.
        if (!pickup.Reusable)
        {
            nearbyPickup = null;
            pickup.gameObject.SetActive(false);
        }

        if (carriedIcon == null)
        {
            GameObject iconObject = new GameObject("CarriedWaste");
            iconObject.transform.SetParent(transform);
            iconObject.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            carriedIcon = iconObject.AddComponent<SpriteRenderer>();
            carriedIcon.sortingOrder = 20;
        }

        Sprite iconSprite = pickup.CarriedSprite != null ? pickup.CarriedSprite : pickup.ItemSprite;
        carriedIcon.sprite = iconSprite;

        // Same size for every item, whatever the image resolution.
        float iconScale = 0.8f / iconSprite.bounds.size.y;
        carriedIcon.transform.localScale = new Vector3(iconScale, iconScale, 1f);
        carriedIcon.gameObject.SetActive(true);

        ShowFeedback(
            "Picked up: " + pickup.ItemName + ". " + BinHint(pickup.WasteType) + " Q = drop.",
            plasticColor
        );
    }

    // Tries to put the carried item in the nearby bin and gives the result.
    private void DepositCarriedWaste()
    {
        string itemName = carriedWaste.ItemName;

        if (nearbyWasteBin.TryDepositWaste(carriedWaste.WasteType))
        {
            itemsSorted++;
            AddPoints(10);
            carriedWaste = null;
            carriedIcon.gameObject.SetActive(false);

            if (!HasGameEnded())
            {
                ShowFeedback(
                    "Correct! The " + itemName + " was sorted. +10 points. Items sorted: " + itemsSorted + ".",
                    organicColor
                );
            }
        }
        else
        {
            AddPoints(-5);

            ShowFeedback(
                "Wrong bin! -5 points. " + BinHint(carriedWaste.WasteType),
                errorColor
            );
        }
    }

    // Explains which bin a waste type belongs in (Colombian color code, Resolution 2184 of 2019).
    private string BinHint(string wasteType)
    {
        if (wasteType == "Sapling")
        {
            return "Take it to the planting spot and press E.";
        }

        if (wasteType == "Water")
        {
            return "Take the water to the planted sapling and press E.";
        }

        return wasteType == "Organic"
            ? "Organic waste goes in the green bin."
            : "Recyclable waste goes in the white bin.";
    }

    /// <summary>Returns true once the sustainability goal has been reached (victory).</summary>
    private bool HasGameEnded()
    {
        return GameManager.Instance != null
            && GameManager.Instance.sustainabilityScore >= 100f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        WasteBin wasteBin = other.GetComponent<WasteBin>();

        if (wasteBin != null)
        {
            nearbyWasteBin = wasteBin;
        }

        WastePickup pickup = other.GetComponent<WastePickup>();

        if (pickup != null)
        {
            nearbyPickup = pickup;

            if (carriedWaste == null)
            {
                ShowFeedback("Press E to pick up the " + pickup.ItemName + ".", plasticColor);
            }
        }

        PipeRepair pipe = other.GetComponent<PipeRepair>();

        if (pipe != null)
        {
            nearbyPipe = pipe;

            if (!pipe.IsRepaired)
            {
                ShowFeedback(RepairInstructions, pipeColor);
            }
        }

        TreePlanting tree = other.GetComponent<TreePlanting>();

        if (tree != null)
        {
            nearbyTree = tree;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        WasteBin wasteBin = other.GetComponent<WasteBin>();

        if (wasteBin != null && wasteBin == nearbyWasteBin)
        {
            nearbyWasteBin = null;
        }

        WastePickup pickup = other.GetComponent<WastePickup>();

        if (pickup != null && pickup == nearbyPickup)
        {
            nearbyPickup = null;
        }

        PipeRepair pipe = other.GetComponent<PipeRepair>();

        if (pipe != null && pipe == nearbyPipe)
        {
            nearbyPipe = null;
        }

        TreePlanting tree = other.GetComponent<TreePlanting>();

        if (tree != null && tree == nearbyTree)
        {
            nearbyTree = null;
        }
    }

    // Shows a message on screen with the given color.
    private void ShowFeedback(string message, Color color)
    {
        // Also announce the message to screen readers (WebGL builds).
        ScreenReaderAnnouncer.Announce(message);

        if (feedbackText != null)
        {
            feedbackText.text = message;
            feedbackText.color = color;
        }
    }
}
