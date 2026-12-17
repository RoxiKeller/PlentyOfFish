using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class FoodCardUI : MonoBehaviour
{
    [SerializeField] private Image foodPicture;
    [SerializeField] private TMP_Text foodName;
    [SerializeField] private Button button;

    public void Initialize(
        FoodData food,
        Action<FoodData> onSelected)
    {
        foodPicture.sprite = food.picture;
        foodName.text = food.foodName;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => onSelected(food)
        );
    }
}