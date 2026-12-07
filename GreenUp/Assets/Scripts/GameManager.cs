using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Central game state for GreenUp: tracks player energy and sustainability progress,
/// decides when the level is won or lost, and lets the player restart the level.
/// Other scripts (WasteBin, PipeRepair, TreePlanting, Hazard, GreenUpUI) talk to this
/// class through <see cref="Instance"/>.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>Globally accessible instance of the manager (one per scene).</summary>
    public static GameManager Instance;

    private const int MaxEnergy = 3;
    private const float MaxSustainability = 100f;

    [Header("Player Stats")]
    [Tooltip("Current player energy. The game is lost when it reaches 0.")]
    public int playerEnergy = MaxEnergy;

    [Tooltip("Sustainability progress from 0 to 100. The level is won at 100.")]
    public float sustainabilityScore = 0f;

    [Header("Game Status UI")]
    [Tooltip("Text shown on screen when the level ends (victory or defeat).")]
    [SerializeField] private TMP_Text statusText;

    [Header("Game Status Audio")]
    [SerializeField] private AudioSource statusAudio;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip gameOverSound;

    [Header("Time Challenge")]
    [Tooltip("Seconds the player has to finish the level once the introduction is over.")]
    [SerializeField] private float timeLimitSeconds = 180f;

    [Tooltip("Key that turns the countdown off or on (accessibility option, WCAG 2.2.1).")]
    [SerializeField] private KeyCode timerToggleKey = KeyCode.T;

    [Header("Restart Settings")]
    [Tooltip("Key that restarts the level once the game has ended.")]
    [SerializeField] private KeyCode restartKey = KeyCode.R;

    // Countdown state: the timer starts when the introduction ends.
    private float timeRemaining;
    private bool timerRunning = false;
    private bool timerEnabled = true;
    private TMP_Text timerText;

    // Points shown in the top-right corner. Correct actions add points, mistakes remove some.
    private int points = 0;
    private TMP_Text pointsText;

    /// <summary>Current points of the player (never below 0).</summary>
    public int Points => points;

    // True once the player has won or lost; blocks any further score or damage changes.
    private bool gameEnded = false;

    /// <summary>True when the level has finished (victory or defeat).</summary>
    public bool IsGameEnded => gameEnded;

    private void Awake()
    {
        // Keep a single manager per scene.
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Make sure we always have an AudioSource for the end-of-game sounds.
        if (statusAudio == null)
        {
            statusAudio = GetComponent<AudioSource>();

            if (statusAudio == null)
            {
                statusAudio = gameObject.AddComponent<AudioSource>();
            }
        }

        statusAudio.playOnAwake = false;
        statusAudio.loop = false;
        statusAudio.spatialBlend = 0f; // 2D sound, not affected by distance.

        // Start every run with a clean state and no leftover message.
        playerEnergy = MaxEnergy;
        sustainabilityScore = 0f;
        timeRemaining = timeLimitSeconds;

        if (statusText != null)
        {
            statusText.text = string.Empty;
        }
    }

    // Creates the points label under the sustainability percentage, on the existing Canvas.
    private void Start()
    {
        Canvas canvas = FindObjectOfType<Canvas>();

        if (canvas == null)
        {
            return;
        }

        pointsText = CreateLabel(canvas, "PointsText", -140f);
        timerText = CreateLabel(canvas, "TimerText", -190f);
        RefreshPointsText();
        RefreshTimerText();
    }

    // Creates a right-aligned text label under the sustainability bar.
    private static TMP_Text CreateLabel(Canvas canvas, string objectName, float y)
    {
        GameObject labelObject = new GameObject(objectName);
        labelObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = labelObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = new Vector2(-20f, y);
        rect.sizeDelta = new Vector2(520f, 50f);

        TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
        label.alignment = TextAlignmentOptions.TopRight;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;

        // Dark teal keeps a contrast of at least 4.5:1 on the sky background.
        label.color = new Color32(0, 50, 56, 255);
        return label;
    }

    /// <summary>Starts the countdown. Called when the introduction ends.</summary>
    public void StartTimer()
    {
        timerRunning = true;
    }

    private void RefreshTimerText()
    {
        if (timerText == null)
        {
            return;
        }

        if (!timerEnabled)
        {
            timerText.text = "Timer off (T)";
            return;
        }

        int seconds = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
        timerText.text = "Time: " + (seconds / 60) + ":" + (seconds % 60).ToString("00") + " (T = off)";
    }

    /// <summary>
    /// Adds (or removes, with a negative value) points. The total never goes below 0
    /// and changes stop once the level has ended.
    /// </summary>
    /// <param name="amount">Points to add, for example 10 for a correctly sorted waste.</param>
    public void AddPoints(int amount)
    {
        if (gameEnded)
        {
            return;
        }

        points = Mathf.Max(0, points + amount);
        RefreshPointsText();
    }

    private void RefreshPointsText()
    {
        if (pointsText != null)
        {
            pointsText.text = "Points: " + points;
        }
    }

    private void OnDestroy()
    {
        // Avoid keeping a reference to a destroyed manager after a scene reload.
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        UpdateTimer();

        // Allow restarting only after the level has ended.
        if (gameEnded && Input.GetKeyDown(restartKey))
        {
            RestartGame();
        }
    }

    // Counts down while the level is running and ends it when the time is up.
    private void UpdateTimer()
    {
        if (gameEnded)
        {
            return;
        }

        // Accessibility: the player can turn the time limit off at any moment.
        if (Input.GetKeyDown(timerToggleKey))
        {
            timerEnabled = !timerEnabled;
            RefreshTimerText();
            ScreenReaderAnnouncer.Announce(timerEnabled ? "Timer on." : "Timer off.");
        }

        if (!timerRunning || !timerEnabled)
        {
            return;
        }

        timeRemaining -= Time.deltaTime;
        RefreshTimerText();

        if (timeRemaining <= 0f)
        {
            TriggerTimeOut();
        }
    }

    private void TriggerTimeOut()
    {
        gameEnded = true;

        ShowStatus(
            "Time is up! You scored " + points + " points. Press " + restartKey + " to try again.",
            new Color32(110, 0, 0, 255)
        );

        PlayStatusSound(gameOverSound);
    }

    /// <summary>
    /// Adds sustainability progress (clamped between 0 and 100) and
    /// triggers victory when the maximum is reached.
    /// </summary>
    /// <param name="amount">Progress to add, for example 25 for one completed action.</param>
    public void AddSustainability(float amount)
    {
        if (gameEnded)
        {
            return;
        }

        sustainabilityScore = Mathf.Clamp(
            sustainabilityScore + amount,
            0f,
            MaxSustainability
        );

        Debug.Log("Sustainability score: " + sustainabilityScore + "%");

        if (sustainabilityScore >= MaxSustainability)
        {
            TriggerVictory();
        }
        else
        {
            // Screen readers cannot see the progress bar, so announce the value.
            ScreenReaderAnnouncer.Announce(
                "Sustainability progress: " + Mathf.RoundToInt(sustainabilityScore) + " percent."
            );
        }
    }

    /// <summary>
    /// Decreases player energy (for example after touching a hazard)
    /// and triggers defeat when it reaches 0.
    /// </summary>
    /// <param name="damage">Amount of energy to remove.</param>
    public void TakeDamage(int damage)
    {
        if (gameEnded)
        {
            return;
        }

        playerEnergy = Mathf.Clamp(playerEnergy - damage, 0, MaxEnergy);

        // Touching a hazard also costs points.
        AddPoints(-10);

        Debug.Log("Player energy left: " + playerEnergy);

        if (playerEnergy <= 0)
        {
            TriggerGameOver();
        }
        else
        {
            // Screen readers cannot see the energy bolts, so announce what is left.
            ScreenReaderAnnouncer.Announce(
                "Ouch! Energy left: " + playerEnergy + " of " + MaxEnergy + "."
            );
        }
    }

    /// <summary>
    /// Reloads the current scene so the player can try again.
    /// Can also be called from a UI Button (OnClick).
    /// </summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void TriggerVictory()
    {
        // Bonus: 10 points for every energy point the player still has.
        AddPoints(playerEnergy * 10);

        // Time bonus: one point for every two seconds left (only if the timer was on).
        if (timerEnabled)
        {
            AddPoints(Mathf.RoundToInt(Mathf.Max(0f, timeRemaining) * 0.5f));
        }
        gameEnded = true;

        Debug.Log("LEVEL COMPLETED - Victory!");

        ShowStatus(
            "Level complete! You reached 100% sustainability with " + points
                + " points. Press "
                + restartKey + " to play again.",
            new Color32(0, 60, 30, 255)
        );

        PlayStatusSound(victorySound);
    }

    private void TriggerGameOver()
    {
        gameEnded = true;

        Debug.Log("GAME OVER - Player has no energy left.");

        ShowStatus(
            "Out of energy! You scored " + points + " points. Take better care of your resources. Press "
                + restartKey + " to try again.",
            new Color32(110, 0, 0, 255)
        );

        PlayStatusSound(gameOverSound);
    }

    // Shows a message on screen using the configured TextMeshPro label.
    private void ShowStatus(string message, Color32 color)
    {
        // Also announce the message to screen readers (WebGL builds).
        ScreenReaderAnnouncer.Announce(message);

        if (statusText == null)
        {
            return;
        }

        statusText.text = message;
        statusText.color = color;
    }

    // Plays an end-of-game sound if both the source and the clip are assigned.
    private void PlayStatusSound(AudioClip clip)
    {
        if (statusAudio != null && clip != null)
        {
            statusAudio.PlayOneShot(clip);
        }
    }
}
