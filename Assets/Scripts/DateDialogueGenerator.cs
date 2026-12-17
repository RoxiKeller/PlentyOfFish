using System.Collections.Generic;
using UnityEngine;

public class DateDialogueGenerator : MonoBehaviour
{
    public List<DialogueLine> GenerateDialogue(
        FishData client,
        FishData partner,
        FoodPreference preference)
    {
        return new List<DialogueLine>
        {
            new DialogueLine(
                FishSpeaker.Client,
                $"Hey {partner.fishName}! Nice to meet you!"
            ),

            new DialogueLine(
                FishSpeaker.Partner,
                $"Nice to meet you too, {client.fishName}!"
            ),

            new DialogueLine(
                FishSpeaker.Client,
                "So, what would you like to eat?"
            ),

            new DialogueLine(
                FishSpeaker.Partner,
                preference.GetDescription()
            )
        };
    }
}