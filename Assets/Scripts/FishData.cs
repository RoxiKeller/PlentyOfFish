using System;
using UnityEngine;

[Serializable]
public class FishData
{
    public string fishName;
    public FishPersonality personality;
    public string[] interests;
    public FishCareer career;

    public int spriteIndex;
    public Color fillColor;
    public Color accentColor;
}