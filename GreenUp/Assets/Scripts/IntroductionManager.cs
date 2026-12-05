
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IntroductionManager : MonoBehaviour
{
    [Header("Introduction UI")]
    [SerializeField] private GameObject introductionPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private Button nextButton;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;

    private int currentMessage = 0;

    private readonly string[] titles =
    {
        "¡Bienvenido a GreenUp!",
        "Situación del entorno",
        "Tu misión",
        "Preparación"
    };

    private readonly string[] messages =
    {
        "Hoy tienes una misión muy importante: ayudar a recuperar el medio ambiente.",
        "Nuestro entorno necesita ayuda. Hay residuos por clasificar, fugas de agua que reparar y espacios donde podemos plantar nuevos árboles.",
        "Para recuperar este lugar, debes clasificar todos los residuos, reparar todas las fugas de agua y plantar todos los árboles del nivel.",
        "Explora el entorno, observa los elementos que te rodean y completa cada misión. ¡Cada acción cuenta!"
    };

    private void Start()
    {
        currentMessage = 0;

        if (playerController != null)
        {
            playerController.SetControlsEnabled(false);
        }

        nextButton.onClick.AddListener(ShowNextMessage);

        ShowMessage();
    }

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

            return;
        }

        ShowMessage();
    }

    private void ShowMessage()
    {
        titleText.text = titles[currentMessage];
        messageText.text = messages[currentMessage];

        TMP_Text buttonText = nextButton.GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
        {
            buttonText.text = currentMessage == messages.Length - 1
                ? "¡Comenzar!"
                : "Siguiente →";
        }
    }

    private void OnDestroy()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(ShowNextMessage);
        }
    }
}
