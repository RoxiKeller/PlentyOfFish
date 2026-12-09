using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class FishCardUI : MonoBehaviour
{
    [SerializeField] private TMP_Text fishName;
    [SerializeField] private FishPortraitUI portrait;
    [SerializeField] private Button button;

    public void Initialize(
        FishData fish,
        Action<FishData> onSelected)
    {
        fishName.text = fish.fishName;
        portrait.Display(fish);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected(fish));
    }
}