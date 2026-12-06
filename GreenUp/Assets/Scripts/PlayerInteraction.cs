using UnityEngine;
using TMPro;

/// <summary>
/// Lets the player interact with nearby objects (waste bins, pipes and planting spots)
/// by pressing the interact key (E or Enter by default, remappable in the Inspector),
/// and shows feedback messages on screen.
/// </summary>
public class PlayerInteraction : MonoBehaviour
{
    private WasteBin nearbyWasteBin;
    private PipeRepair nearbyPipe;
    private TreePlanting nearbyTree;

    // Current step of the pipe repair sequence (1 to 3).
    private int currentPipeStep = 1;

    [Header("Interaction Keys (can be remapped)")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode alternativeInteractKey = KeyCode.Return;

    [Header("UI Feedback")]
    [SerializeField] private TMP_Text feedbackText;

    // Message colors. Dark tones are used so the text stays readable on the light sky.
    private readonly Color32 plasticColor = new Color32(70, 70, 70, 255);
    private readonly Color32 organicColor = new Color32(46, 125, 50, 255);
    private readonly Color32 treeColor = new Color32(46, 125, 50, 255);
    private readonly Color32 pipeColor = new Color32(0, 105, 110, 255);
    private readonly Color32 errorColor = new Color32(183, 28, 28, 255);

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

        // Waste classification
        if (nearbyWasteBin != null && interactionPressed)
        {
            if (nearbyWasteBin.gameObject.name.Contains("Plastic"))
            {
                nearbyWasteBin.TryDepositWaste("Plastic");

                if (!HasGameEnded())
                {
                    ShowFeedback(
                        "Recyclable waste sorted correctly!",
                        plasticColor
                    );
                }
            }
            else if (nearbyWasteBin.gameObject.name.Contains("Organic"))
            {
                nearbyWasteBin.TryDepositWaste("Organic");

                if (!HasGameEnded())
                {
                    ShowFeedback(
                        "Organic waste sorted correctly!",
                        organicColor
                    );
                }
            }
            else
            {
                ShowFeedback(
                    "Unrecognized bin!",
                    errorColor
                );
            }
        }

        // Pipe repair
        if (nearbyPipe != null && interactionPressed)
        {
            if (!nearbyPipe.IsRepaired)
            {
                bool stepCompleted =
                    nearbyPipe.ExecuteRepairStep(currentPipeStep);

                if (HasGameEnded())
                {
                    return;
                }

                if (!stepCompleted)
                {
                    ShowFeedback(
                        "Wrong order! Try again.",
                        errorColor
                    );

                    currentPipeStep = 1;
                }
                else
                {
                    if (currentPipeStep == 3)
                    {
                        ShowFeedback(
                            "Leak fully repaired!",
                            pipeColor
                        );

                        currentPipeStep = 1;
                    }
                    else
                    {
                        ShowFeedback(
                            "Step " + currentPipeStep + " completed!",
                            pipeColor
                        );

                        currentPipeStep++;
                    }
                }
            }
            else
            {
                ShowFeedback(
                    "The leak is already repaired!",
                    pipeColor
                );
            }
        }

        // Tree planting
        if (nearbyTree != null && interactionPressed)
        {
            nearbyTree.TryPlantTree(
                "Urban Tree",
                "Urban Soil"
            );

            if (!HasGameEnded())
            {
                ShowFeedback(
                    "Tree planted successfully!",
                    treeColor
                );
            }
        }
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

        PipeRepair pipe = other.GetComponent<PipeRepair>();

        if (pipe != null)
        {
            nearbyPipe = pipe;
            currentPipeStep = 1;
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

        PipeRepair pipe = other.GetComponent<PipeRepair>();

        if (pipe != null && pipe == nearbyPipe)
        {
            nearbyPipe = null;
            currentPipeStep = 1;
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
