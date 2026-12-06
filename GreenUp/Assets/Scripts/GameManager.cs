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

    [Header("Restart Settings")]
    [Tooltip("Key that restarts the level once the game has ended.")]
    [SerializeField] private KeyCode restartKey = KeyCode.R;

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

        if (statusText != null)
        {
            statusText.text = string.Empty;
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
        // Allow restarting only after the level has ended.
        if (gameEnded && Input.GetKeyDown(restartKey))
        {
            RestartGame();
        }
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
        gameEnded = true;

        Debug.Log("LEVEL COMPLETED - Victory!");

        ShowStatus(
            "Level complete! You reached 100% sustainability. Press "
                + restartKey + " to play again.",
            new Color32(0, 90, 45, 255)
        );

        PlayStatusSound(victorySound);
    }

    private void TriggerGameOver()
    {
        gameEnded = true;

        Debug.Log("GAME OVER - Player has no energy left.");

        ShowStatus(
            "Out of energy! Take better care of your resources. Press "
                + restartKey + " to try again.",
            new Color32(150, 0, 0, 255)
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
