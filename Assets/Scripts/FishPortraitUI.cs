using UnityEngine;
using UnityEngine.UI;

public class FishPortraitUI : MonoBehaviour
{
    [SerializeField] private Image outlineImage;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image accentImage;

    [SerializeField] private Sprite[] outlineSprites;
    [SerializeField] private Sprite[] fillSprites;
    [SerializeField] private Sprite[] accentSprites;

    public void Display(FishData fish)
    {
        int index = fish.spriteIndex;

        outlineImage.sprite = outlineSprites[index];
        fillImage.sprite = fillSprites[index];
        accentImage.sprite = accentSprites[index];

        fillImage.color = fish.fillColor;
        accentImage.color = fish.accentColor;
    }
}