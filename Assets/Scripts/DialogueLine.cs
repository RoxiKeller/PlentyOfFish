using System;

public enum FishSpeaker
{
    Client,
    Partner
}

[Serializable]
public class DialogueLine
{
    public FishSpeaker speaker;
    public string text;

    public DialogueLine(FishSpeaker speaker, string text)
    {
        this.speaker = speaker;
        this.text = text;
    }
}