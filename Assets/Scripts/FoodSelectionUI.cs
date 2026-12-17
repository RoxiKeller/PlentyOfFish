using UnityEngine;
using System;
using System.Collections.Generic;

public class FoodSelectionUI : MonoBehaviour
{
    [SerializeField] private Transform foodCardContainer;
    [SerializeField] private FoodCardUI foodCardPrefab;

    public void Show(
        List<FoodData> dishes,
        Action<FoodData> onSelected)
    {
        ClearCards();

        gameObject.SetActive(true);

        foreach (FoodData food in dishes)
        {
            FoodCardUI card = Instantiate(
                foodCardPrefab,
                foodCardContainer
            );

            card.Initialize(food, onSelected);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void ClearCards()
    {
        foreach (Transform child in foodCardContainer)
        {
            Destroy(child.gameObject);
        }
    }
}