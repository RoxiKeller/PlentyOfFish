using UnityEngine;
using System.Collections.Generic;

public class FoodGenerator : MonoBehaviour
{
    [SerializeField] private FoodData[] availableDishes;

    public List<FoodData> GenerateDishes()
    {
        List<FoodData> pool = new(availableDishes);
        List<FoodData> dishes = new();

        for (int i = 0; i < 3 && pool.Count > 0; i++)
        {
            int index = Random.Range(0, pool.Count);

            dishes.Add(pool[index]);
            pool.RemoveAt(index);
        }

        return dishes;
    }

    public FoodPreference GeneratePreference(
        List<FoodData> dishes)
    {
        FoodData randomDish = dishes[
            Random.Range(0, dishes.Count)
        ];

        return new FoodPreference(randomDish);
    }
}