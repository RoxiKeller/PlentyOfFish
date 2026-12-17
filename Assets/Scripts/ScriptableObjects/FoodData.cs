using UnityEngine;

public enum FoodTemperature
{
    Hot,
    Cold
}

public enum MeatType
{
    RedMeat,
    WhiteMeat,
    NoMeat
}

[CreateAssetMenu(
    fileName = "NewDish",
    menuName = "Fish Matchmaker/Dish"
)]
public class FoodData : ScriptableObject
{
    public string foodName;
    public Sprite picture;

    public FoodTemperature temperature;
    public MeatType meatType;
}