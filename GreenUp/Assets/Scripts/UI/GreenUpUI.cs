using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Updates the HUD: the three energy bolts and the sustainability bar with its percentage.
/// It reads the values from the GameManager and refreshes the UI only when they change.
/// </summary>
public class GreenUpUI : MonoBehaviour
{
    [Header("Energy UI")]
    [Tooltip("Exactly three images, one for each unit of player energy.")]
    [SerializeField] private Image[] energyBolts = new Image[3];

    [SerializeField] private Color activeBoltColor = Color.white;
    [SerializeField] private Color inactiveBoltColor = new Color(0.45f, 0.45f, 0.45f, 1f);

    [Header("Sustainability UI")]
    [Tooltip("Image (Filled type) that shows the sustainability progress.")]
    [SerializeField] private Image sustainabilityFill;

    [Tooltip("Text that shows the sustainability percentage.")]
    [SerializeField] private TMP_Text sustainabilityText;

    // Last values shown, used to avoid updating the UI every frame.
    private int lastEnergy = -1;
    private float lastSustainability = -1f;

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;

        if (gameManager == null)
        {
            return;
        }

        // Read and limit the current game values.
        int currentEnergy = Mathf.Clamp(gameManager.playerEnergy, 0, 3);
        float currentSustainability = Mathf.Clamp(
            gameManager.sustainabilityScore, 0f, 100f
        );

        // Update the energy UI only when the value changes.
        if (currentEnergy != lastEnergy)
        {
            UpdateEnergyUI(currentEnergy);
            lastEnergy = currentEnergy;
        }

        // Update the sustainability UI only when the value changes.
        if (!Mathf.Approximately(currentSustainability, lastSustainability))
        {
            UpdateSustainabilityUI(currentSustainability);
            lastSustainability = currentSustainability;
        }
    }

    // Colors the bolts: the first "energy" bolts are active, the rest are dimmed.
    private void UpdateEnergyUI(int energy)
    {
        if (energyBolts == null || energyBolts.Length != 3)
        {
            Debug.LogWarning("GreenUpUI: assign exactly three energy indicators.");
            return;
        }

        for (int i = 0; i < energyBolts.Length; i++)
        {
            if (energyBolts[i] != null)
            {
                energyBolts[i].color = i < energy
                    ? activeBoltColor
                    : inactiveBoltColor;
            }
        }
    }

    // Updates the sustainability bar and the percentage text.
    private void UpdateSustainabilityUI(float sustainability)
    {
        if (sustainabilityFill != null)
        {
            sustainabilityFill.fillAmount = sustainability / 100f;
        }

        if (sustainabilityText != null)
        {
            sustainabilityText.text = Mathf.RoundToInt(sustainability) + "%";
        }
    }
}
