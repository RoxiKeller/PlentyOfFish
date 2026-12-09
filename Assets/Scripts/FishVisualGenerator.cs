using UnityEngine;

public class FishVisualGenerator : MonoBehaviour
{
    [Header("Renderers")]
    [SerializeField] private SpriteRenderer outlineRenderer;
    [SerializeField] private SpriteRenderer fillRenderer;
    [SerializeField] private SpriteRenderer accentRenderer;

    [Header("Fish sprites")]
    [SerializeField] private Sprite[] outlineSprites;
    [SerializeField] private Sprite[] fillSprites;
    [SerializeField] private Sprite[] accentSprites;

    [Header("Possible colors")]
    [SerializeField] private Color[] fillColors;
    [SerializeField] private Color[] accentColors;

    private void Start()
    {
        GenerateFishVisual();
    }

    [ContextMenu("Generate Fish Visual")]
    public void GenerateFishVisual()
    {
        if (outlineSprites.Length == 0 ||
            outlineSprites.Length != fillSprites.Length ||
            outlineSprites.Length != accentSprites.Length)
        {
            Debug.LogWarning("Missing or mismatched fish sprites.");
            return;
        }

        int index = Random.Range(0, outlineSprites.Length);

        outlineRenderer.sprite = outlineSprites[index];
        fillRenderer.sprite = fillSprites[index];
        accentRenderer.sprite = accentSprites[index];

        fillRenderer.color = GetRandomColor(fillColors);
        accentRenderer.color = GetRandomColor(accentColors);
    }

    private Color GetRandomColor(Color[] colors)
    {
        if (colors.Length > 0)
        {
            return colors[Random.Range(0, colors.Length)];
        }

        return Random.ColorHSV(
            0f, 1f,
            0.6f, 1f,
            0.7f, 1f
        );
    }
}