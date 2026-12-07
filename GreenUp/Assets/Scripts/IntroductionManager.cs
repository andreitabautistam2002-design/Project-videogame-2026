using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Shows the introduction panel at the start of the level, one message at a time,
/// and keeps the player frozen until the introduction is finished.
/// The button or Enter advance the messages, and every message is also announced
/// to screen readers (WebGL builds).
/// </summary>
public class IntroductionManager : MonoBehaviour
{
    [Header("Introduction UI")]
    [SerializeField] private GameObject introductionPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button nextButton;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;

    // Stays true after the first play, so restarting the level (R key) skips the introduction.
    private static bool introductionAlreadyShown = false;

    private int currentMessage = 0;

    private readonly string[] titles =
    {
        "Welcome to GreenUp!",
        "State of the Environment",
        "Your Mission",
        "Get Ready"
    };

    private readonly string[] messages =
    {
        "Today you have a very important mission: help restore the environment.",
        "Our environment needs help. There is waste in the street, water leaks to repair, and spaces where new trees can be planted.",
        "Pick up the waste with E and carry it to the right bin: white for recyclables, green for organic waste. Then repair the leak and plant the tree.",
        "Explore your surroundings, look at the objects around you, and complete each mission. Every action counts!"
    };

    private void Start()
    {
        if (introductionAlreadyShown)
        {
            // Restarted level: hide the introduction and let the player move right away.
            introductionPanel.SetActive(false);

            if (playerController != null)
            {
                playerController.SetControlsEnabled(true);
            }

            StartTimer();
            return;
        }

        introductionAlreadyShown = true;
        currentMessage = 0;

        // Freeze the player while the introduction is on screen.
        if (playerController != null)
        {
            playerController.SetControlsEnabled(false);
        }

        nextButton.onClick.AddListener(ShowNextMessage);

        ShowMessage();
    }

    // Enter also advances the introduction, so the mouse is not required.
    private void Update()
    {
        if (introductionPanel == null || !introductionPanel.activeInHierarchy)
        {
            return;
        }

        // Space is not used here because it is the jump key and would also make the player jump.
        if (Input.GetKeyDown(KeyCode.Return)
            || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ShowNextMessage();
        }
    }

    // Tells the GameManager to start the level countdown.
    private void StartTimer()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartTimer();
        }
    }

    private void OnDestroy()
    {
        // Remove the listener so the button does not keep a reference to this object.
        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(ShowNextMessage);
        }
    }

    /// <summary>Moves to the next message, or closes the panel and unfreezes the player at the end.</summary>
    private void ShowNextMessage()
    {
        currentMessage++;

        if (currentMessage >= messages.Length)
        {
            introductionPanel.SetActive(false);

            if (playerController != null)
            {
                playerController.SetControlsEnabled(true);
            }

            StartTimer();

            ScreenReaderAnnouncer.Announce(
                "Introduction finished. Move with A and D or the arrow keys, jump with Space, "
                + "interact with E or Enter. Pick up the waste and take it to the white or green bin, "
                + "repair the pipe in three steps, and plant the tree. Avoid the spikes."
            );

            return;
        }

        ShowMessage();
    }

    // Updates the title, the message and the button label for the current step.
    private void ShowMessage()
    {
        titleText.text = titles[currentMessage];
        messageText.text = messages[currentMessage];

        ScreenReaderAnnouncer.Announce(
            titles[currentMessage] + ". " + messages[currentMessage] + " Press Enter to continue."
        );

        TMP_Text buttonText = nextButton.GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
        {
            buttonText.text = currentMessage == messages.Length - 1
                ? "Start!"
                : "Next >";
        }
    }
}
