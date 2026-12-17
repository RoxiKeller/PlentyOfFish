using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class DateUI : MonoBehaviour
{
    [Header("Fish Portraits")]
    [SerializeField] private FishPortraitUI clientPortrait;
    [SerializeField] private FishPortraitUI partnerPortrait;

    [Header("Fish Canvas Groups")]
    [SerializeField] private CanvasGroup clientGroup;
    [SerializeField] private CanvasGroup partnerGroup;

    [Header("Dialogue UI")]
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button dialogueButton;

    [Header("References")]
    [SerializeField] private DateDialogueGenerator dialogueGenerator;
    [SerializeField] private GameObject matchmakingPanel;

    [Header("Food Challenge")]
    [SerializeField] private FoodGenerator foodGenerator;
    [SerializeField] private FoodSelectionUI foodSelectionUI;

    private FishData client;
    private FishData partner;

    private List<DialogueLine> dialogue;
    private int currentLine;

    private List<FoodData> availableDishes;
    private FoodPreference foodPreference;

    private bool waitingForFood;
    private bool foodSelected;

    private void Awake()
    {
        dialogueButton.onClick.AddListener(NextLine);
    }

    public void BeginDate(FishData client, FishData partner)
    {
        this.client = client;
        this.partner = partner;

        matchmakingPanel.SetActive(false);
        gameObject.SetActive(true);

        clientPortrait.Display(client);
        partnerPortrait.Display(partner);

        foodSelectionUI.Hide();

        waitingForFood = false;
        foodSelected = false;

        dialogueButton.interactable = true;

        // Generate the three available dishes
        availableDishes = foodGenerator.GenerateDishes();

        // Generate a preference based on those dishes
        foodPreference = foodGenerator.GeneratePreference(
            availableDishes
        );

        // Generate the opening conversation
        dialogue = dialogueGenerator.GenerateDialogue(
            client,
            partner,
            foodPreference
        );

        currentLine = 0;

        DisplayLine();
    }

    private void DisplayLine()
    {
        DialogueLine line = dialogue[currentLine];

        bool clientSpeaking =
            line.speaker == FishSpeaker.Client;

        speakerName.text = clientSpeaking
            ? client.fishName
            : partner.fishName;

        dialogueText.text = line.text;

        clientGroup.alpha = clientSpeaking ? 1f : 0.5f;
        partnerGroup.alpha = clientSpeaking ? 0.5f : 1f;
    }

    public void NextLine()
    {
        if (dialogue == null || waitingForFood)
            return;

        currentLine++;

        if (currentLine >= dialogue.Count)
        {
            if (!foodSelected)
                ShowFoodSelection();
            else
                EndDate();

            return;
        }

        DisplayLine();
    }

    private void ShowFoodSelection()
    {
        waitingForFood = true;

        // Prevent advancing while choosing food
        dialogueButton.interactable = false;

        foodSelectionUI.Show(
            availableDishes,
            SelectFood
        );
    }

    private void SelectFood(FoodData food)
    {
        bool correct = foodPreference.Matches(food);

        waitingForFood = false;
        foodSelected = true;

        foodSelectionUI.Hide();

        dialogueButton.interactable = true;

        dialogue = new List<DialogueLine>
        {
            new DialogueLine(
                FishSpeaker.Client,
                $"How about {food.foodName}?"
            ),

            new DialogueLine(
                FishSpeaker.Partner,
                correct
                    ? "That sounds delicious! Great choice!"
                    : "Oh... I was hoping for something different."
            )
        };

        currentLine = 0;

        DisplayLine();
    }

    private void EndDate()
    {
        dialogue = null;

        foodSelectionUI.Hide();

        gameObject.SetActive(false);
        matchmakingPanel.SetActive(true);
    }
}