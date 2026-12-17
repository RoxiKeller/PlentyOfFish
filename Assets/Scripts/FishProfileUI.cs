using UnityEngine;
using TMPro;
using System.Linq;

public class FishProfileUI : MonoBehaviour
{
    [SerializeField] private FishPortraitUI portrait;
    [SerializeField] private TMP_Text fishName;
    [SerializeField] private TMP_Text personality;
    [SerializeField] private TMP_Text career;
    [SerializeField] private TMP_Text careerLevel;
    [SerializeField] private TMP_Text[] interests;

    [SerializeField] private Color normalColor = Color.black;
    [SerializeField] private Color matchingColor = Color.green;

    public void Display(FishData fish, FishData other = null)
    {
        portrait.Display(fish);

        fishName.text = fish.fishName;
        personality.text = fish.personality.personalityName;
        career.text = fish.career.careerName;
        careerLevel.text = fish.career.level.ToString();

        personality.color =
            other != null && fish.personality == other.personality
            ? matchingColor
            : normalColor;

        for (int i = 0; i < interests.Length; i++)
        {
            bool exists = i < fish.interests.Length;
            interests[i].gameObject.SetActive(exists);

            if (!exists)
                continue;

            interests[i].text = fish.interests[i];

            interests[i].color =
                other != null &&
                other.interests.Contains(fish.interests[i])
                ? matchingColor
                : normalColor;
        }
    }
}