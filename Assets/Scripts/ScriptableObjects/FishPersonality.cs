using UnityEngine;

[CreateAssetMenu(menuName = "Fish/Personality")]
public class FishPersonality : ScriptableObject
{
    public string personalityName;
    public string[] interests;
    public FishCareer[] careers;
}