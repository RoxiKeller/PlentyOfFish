using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class FishGenerator : MonoBehaviour
{
    [SerializeField] private FishPersonality[] personalities;
    [SerializeField] private string[] fishNames;
    [SerializeField] private string[] careers;
    [SerializeField] private int fishSpriteCount = 4;
    [SerializeField] private Color[] fillColors;
    [SerializeField] private Color[] accentColors;

    private void Start()
    {
        FishData fish = GenerateFish();

        Debug.Log(
            $"Name: {fish.fishName}\n" +
            $"Personality: {fish.personality.personalityName}\n" +
            $"Career: {fish.career.careerName}\n" +
            $"Career Level: {fish.career.level}\n" +
            $"Interests: {string.Join(", ", fish.interests)}"
        );
    }

    public FishData GenerateFish()
    {
        FishPersonality personality =
            personalities[Random.Range(0, personalities.Length)];

        List<string> pool = personality.interests
            .Distinct().ToList();

        List<string> interests = new();

        // Two personality-specific interests
        for (int i = 0; i < 2; i++)
        {
            int index = Random.Range(0, pool.Count);

            interests.Add(pool[index]);
            pool.RemoveAt(index);
        }

        // One wildcard interest
        string[] wildcardPool = personalities
            .Where(p => p != personality)
            .SelectMany(p => p.interests)
            .Distinct()
            .Where(i => !interests.Contains(i))
            .ToArray();

        interests.Add(wildcardPool[
            Random.Range(0, wildcardPool.Length)
        ]);

        return new FishData
        {
            fishName = fishNames[Random.Range(0, fishNames.Length)],
            personality = personality,
            interests = interests.ToArray(),
            career = GenerateCareer(personality),

            // Generate the fish's appearance
            spriteIndex = Random.Range(0, fishSpriteCount),
            fillColor = GetRandomColor(fillColors),
            accentColor = GetRandomColor(accentColors)
        };
    }

    private Color GetRandomColor(Color[] colors)
    {
        if (colors.Length > 0)
            return colors[Random.Range(0, colors.Length)];

        return Random.ColorHSV(
            0f, 1f,
            0.6f, 1f,
            0.7f, 1f
        );
    }

    private FishCareer GenerateCareer(FishPersonality personality)
    {
        float roll = Random.value;

        CareerLevel level;

        if (roll < 0.3f)
            level = CareerLevel.Meh;
        else if (roll < 0.8f)
            level = CareerLevel.Ok;
        else
            level = CareerLevel.Great;

        FishCareer[] pool = personality.careers
            .Where(c => c.level == level)
            .ToArray();

        // Fallback if no careers exist for this level
        if (pool.Length == 0)
            pool = personality.careers;

        return pool[Random.Range(0, pool.Length)];
    }
}