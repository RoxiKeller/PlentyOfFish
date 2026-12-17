using System;

[Serializable]
public class FoodPreference
{
    public FoodTemperature temperature;
    public MeatType meatType;

    public FoodPreference(FoodData food)
    {
        temperature = food.temperature;
        meatType = food.meatType;
    }

    public bool Matches(FoodData food)
    {
        return food.temperature == temperature &&
               food.meatType == meatType;
    }

    public string GetDescription()
    {
        string meat = meatType switch
        {
            MeatType.RedMeat => "with red meat",
            MeatType.WhiteMeat => "with white meat",
            MeatType.NoMeat => "without meat",
            _ => ""
        };

        return $"I'd like something " +
               $"{temperature.ToString().ToLower()} " +
               $"{meat}, please!";
    }
}