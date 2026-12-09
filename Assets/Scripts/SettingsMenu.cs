using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button backButton;
    [SerializeField] private Sprite buttonSprite;

    private TextMeshProUGUI masterValue;
    private TextMeshProUGUI musicValue;
    private TextMeshProUGUI sfxValue;
    private bool bound;

    private void Awake()
    {
        if (masterSlider == null || musicSlider == null || sfxSlider == null)
            BuildUi();

        Bind();
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    private void Bind()
    {
        if (bound)
            return;

        BindSlider(masterSlider, masterValue, GameAudio.SetMaster);
        BindSlider(musicSlider, musicValue, GameAudio.SetMusic);
        BindSlider(sfxSlider, sfxValue, GameAudio.SetSfx);

        if (backButton != null)
        {
            backButton.onClick.AddListener(Close);

            if (backButton.GetComponent<MenuButtonAnimator>() == null)
                backButton.gameObject.AddComponent<MenuButtonAnimator>();
        }

        bound = true;
    }

    private void Refresh()
    {
        SetSlider(masterSlider, masterValue, GameAudio.GetMaster());
        SetSlider(musicSlider, musicValue, GameAudio.GetMusic());
        SetSlider(sfxSlider, sfxValue, GameAudio.GetSfx());
    }

    private void Close()
    {
        MainMenu menu = FindAnyObjectByType<MainMenu>();
        if (menu != null)
            menu.CloseSettings();
    }

    private void BuildUi()
    {
        Sprite panelSprite = RoundedSprite();
        Sprite knobSprite = KnobSprite();

        Image dim = CreateImage("Dim", transform, null);
        Stretch(dim.rectTransform);
        dim.color = new Color(0.04f, 0.1f, 0.16f, 0.55f);
        Button dimButton = dim.gameObject.AddComponent<Button>();
        dimButton.transition = Selectable.Transition.None;
        dimButton.onClick.AddListener(Close);

        Image card = CreateImage("Card", transform, panelSprite);
        RectTransform cardRect = card.rectTransform;
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.pivot = new Vector2(0.5f, 0.5f);
        cardRect.sizeDelta = new Vector2(780f, 660f);
        card.color = new Color(0.93f, 0.97f, 1f, 0.98f);
        card.type = Image.Type.Sliced;

        CreateLabel(cardRect, "Title", "Settings", 54, new Vector2(0f, 240f), new Vector2(640f, 80f), TextAlignmentOptions.Center);

        masterValue = CreateRow(cardRect, "Master", new Vector2(0f, 110f), panelSprite, knobSprite, out masterSlider);
        musicValue = CreateRow(cardRect, "Music", new Vector2(0f, 10f), panelSprite, knobSprite, out musicSlider);
        sfxValue = CreateRow(cardRect, "Effects", new Vector2(0f, -90f), panelSprite, knobSprite, out sfxSlider);

        backButton = CreateBackButton(cardRect, buttonSprite != null ? buttonSprite : panelSprite);
    }

    private TextMeshProUGUI CreateRow(RectTransform parent, string label, Vector2 position, Sprite panelSprite, Sprite knobSprite, out Slider slider)
    {
        CreateLabel(parent, label + " Label", label, 32, position + new Vector2(-270f, 0f), new Vector2(180f, 50f), TextAlignmentOptions.MidlineLeft);
        slider = CreateSlider(parent, label + " Slider", position + new Vector2(20f, 0f), panelSprite, knobSprite);
        return CreateLabel(parent, label + " Value", "80%", 28, position + new Vector2(300f, 0f), new Vector2(90f, 50f), TextAlignmentOptions.MidlineRight);
    }

    private Slider CreateSlider(RectTransform parent, string name, Vector2 position, Sprite panelSprite, Sprite knobSprite)
    {
        RectTransform root = CreateRect(name, parent);
        root.anchoredPosition = position;
        root.sizeDelta = new Vector2(360f, 36f);

        Image background = CreateImage("Background", root, panelSprite);
        Stretch(background.rectTransform);
        background.color = new Color(0.74f, 0.83f, 0.9f, 1f);
        background.type = Image.Type.Sliced;

        RectTransform fillArea = CreateRect("Fill Area", root);
        fillArea.anchorMin = new Vector2(0f, 0.25f);
        fillArea.anchorMax = new Vector2(1f, 0.75f);
        fillArea.offsetMin = new Vector2(8f, 0f);
        fillArea.offsetMax = new Vector2(-8f, 0f);

        Image fill = CreateImage("Fill", fillArea, panelSprite);
        Stretch(fill.rectTransform);
        fill.color = new Color(0.18f, 0.55f, 0.72f, 1f);
        fill.type = Image.Type.Sliced;

        RectTransform handleArea = CreateRect("Handle Slide Area", root);
        Stretch(handleArea);
        handleArea.offsetMin = new Vector2(12f, 0f);
        handleArea.offsetMax = new Vector2(-12f, 0f);

        Image handle = CreateImage("Handle", handleArea, knobSprite);
        handle.rectTransform.sizeDelta = new Vector2(28f, 28f);
        handle.color = Color.white;

        Slider slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        return slider;
    }

    private Button CreateBackButton(RectTransform parent, Sprite sprite)
    {
        Image image = CreateImage("Back", parent, sprite);
        RectTransform rect = image.rectTransform;
        rect.anchoredPosition = new Vector2(0f, -230f);
        rect.sizeDelta = new Vector2(400f, 100f);
        image.type = sprite == buttonSprite ? Image.Type.Simple : Image.Type.Sliced;
        image.color = Color.white;

        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        TextMeshProUGUI label = CreateLabel(rect, "Text", "Back", 32, Vector2.zero, rect.sizeDelta, TextAlignmentOptions.Center);
        label.raycastTarget = false;

        return button;
    }

    private static void BindSlider(Slider slider, TextMeshProUGUI valueLabel, UnityEngine.Events.UnityAction<float> set)
    {
        if (slider == null)
            return;

        slider.onValueChanged.AddListener(value =>
        {
            set(value);
            SetValueText(valueLabel, value);
        });
    }

    private static void SetSlider(Slider slider, TextMeshProUGUI valueLabel, float value)
    {
        if (slider != null)
            slider.SetValueWithoutNotify(value);

        SetValueText(valueLabel, value);
    }

    private static void SetValueText(TextMeshProUGUI label, float value)
    {
        if (label != null)
            label.text = Mathf.RoundToInt(value * 100f) + "%";
    }

    private static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, float size, Vector2 position, Vector2 sizeDelta, TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(name, parent);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;

        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = new Color(0.19607843f, 0.19607843f, 0.19607843f, 1f);
        label.raycastTarget = false;

        if (TMP_Settings.defaultFontAsset != null)
            label.font = TMP_Settings.defaultFontAsset;

        return label;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite)
    {
        RectTransform rect = CreateRect(name, parent);
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = true;
        return image;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.layer = 5;
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    private static Sprite roundedSprite;
    private static Sprite knobSprite;

    private static Sprite RoundedSprite()
    {
        if (roundedSprite == null)
            roundedSprite = CreateSprite(64, 16, false);

        return roundedSprite;
    }

    private static Sprite KnobSprite()
    {
        if (knobSprite == null)
            knobSprite = CreateSprite(32, 16, true);

        return knobSprite;
    }

    private static Sprite CreateSprite(int size, int radius, bool circle)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.HideAndDontSave;

        Color[] pixels = new Color[size * size];
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha;
                if (circle)
                {
                    float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                    alpha = Mathf.Clamp01(half - distance);
                }
                else
                {
                    float dx = Mathf.Max(Mathf.Abs(x + 0.5f - half) - (half - radius), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y + 0.5f - half) - (half - radius), 0f);
                    alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                }

                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        Vector4 border = circle ? Vector4.zero : new Vector4(radius, radius, radius, radius);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }
}
