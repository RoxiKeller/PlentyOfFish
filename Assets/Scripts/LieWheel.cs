using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LieWheel : MonoBehaviour
{
    public const int SliceCount = 10;
    private const float SliceAngle = 360f / SliceCount;

    [SerializeField, Range(0f, 1f)] private float successChance = 0.5f;

    [Header("Slice art")]
    [SerializeField] private Sprite notCaughtSlice;
    [SerializeField] private Sprite caughtSlice;

    [Header("Spin")]
    [Tooltip("Shortest spin, in seconds.")]
    [SerializeField] private float minSpinDuration = 4.8f;
    [Tooltip("Longest spin, in seconds. The time is chosen at random between these two, and that is what decides the slice.")]
    [SerializeField] private float maxSpinDuration = 7.2f;
    [Tooltip("How far the wheel would turn each second at the start of the brake. A longer time turns farther, so it stops on a different slice.")]
    [SerializeField] private float spinDegreesPerSecond = 430f;
    [Tooltip("How the wheel brakes. 2 slows at a steady rate until it stops. Lower keeps more of the turn in the slow ending. Speed only falls.")]
    [SerializeField, Range(1.2f, 3f)] private float slowdown = 2f;

    private readonly bool[] notCaught = new bool[SliceCount];
    private RectTransform wheel;
    private RectTransform pointer;
    private Button spinButton;
    private TextMeshProUGUI resultLabel;
    private Tween spinTween;
    private Tween pointerTween;
    private int lastBoundary;
    private bool spinning;

    public event Action<bool> SpinFinished;

    private void Awake()
    {
        Build();
        ApplyChance(successChance);
    }

    private void OnDestroy()
    {
        spinTween?.Kill();
        pointerTween?.Kill();
    }

    public void Open(float chance)
    {
        if (spinning)
            return;

        if (chance > 1f)
            chance /= 100f;

        successChance = Mathf.Clamp01(chance);

        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
            return;
        }

        if (!spinning)
            ApplyChance(successChance);
    }

    public void SetSuccessChance(float chance)
    {
        Open(chance);
    }

    public void Spin()
    {
        if (spinning || wheel == null)
            return;

        spinning = true;
        if (spinButton != null)
            spinButton.interactable = false;

        resultLabel.text = string.Empty;
        lastBoundary = BoundaryIndex();

        float minDuration = Mathf.Max(0.2f, Mathf.Min(minSpinDuration, maxSpinDuration));
        float maxDuration = Mathf.Max(minDuration, Mathf.Max(minSpinDuration, maxSpinDuration));
        float duration = UnityEngine.Random.Range(minDuration, maxDuration);
        float delta = -Mathf.Max(1f, spinDegreesPerSecond) * duration;

        spinTween?.Kill();
        spinTween = wheel
            .DOLocalRotate(new Vector3(0f, 0f, delta), duration, RotateMode.LocalAxisAdd)
            .SetEase(Coast)
            .OnUpdate(TickIfBoundaryPassed)
            .OnComplete(FinishSpin);
    }

    private float Coast(float time, float duration, float overshoot, float period)
    {
        float t = duration <= 0.0001f ? 1f : Mathf.Clamp01(time / duration);
        return 1f - Mathf.Pow(1f - t, Mathf.Max(1.01f, slowdown));
    }

    private void FinishSpin()
    {
        spinning = false;
        int index = LandedIndex();
        bool safe = notCaught[index];

        resultLabel.text = safe ? "Not caught" : "Caught";
        resultLabel.color = safe
            ? new Color(0.45f, 0.95f, 0.55f, 1f)
            : new Color(1f, 0.42f, 0.38f, 1f);

        resultLabel.transform.DOKill();
        resultLabel.transform.localScale = Vector3.one;
        resultLabel.transform.DOPunchScale(new Vector3(0.08f, 0.08f, 0f), 0.3f, 5, 0.5f);

        if (spinButton != null)
            spinButton.interactable = true;

        SpinFinished?.Invoke(safe);
    }

    private void TickIfBoundaryPassed()
    {
        int boundary = BoundaryIndex();
        if (boundary == lastBoundary)
            return;

        lastBoundary = boundary;
        KnockPointer();
    }

    private void KnockPointer()
    {
        if (pointer == null)
            return;

        pointerTween?.Kill();
        pointerTween = pointer
            .DOLocalRotate(new Vector3(0f, 0f, 26f), 0.07f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                pointerTween = pointer.DOLocalRotate(Vector3.zero, 0.22f).SetEase(Ease.OutSine);
            });
    }

    private int BoundaryIndex()
    {
        float angle = Mathf.Repeat(wheel.localEulerAngles.z, 360f);
        return Mathf.FloorToInt((angle + SliceAngle * 0.5f) / SliceAngle);
    }

    private int LandedIndex()
    {
        return BoundaryIndex() % SliceCount;
    }

    private void ApplyChance(float chance)
    {
        int safeCount = Mathf.Clamp(Mathf.FloorToInt(chance * SliceCount + 0.5f), 0, SliceCount);
        int caughtCount = SliceCount - safeCount;

        for (int i = 0; i < SliceCount; i++)
            notCaught[i] = true;

        for (int i = 0; i < caughtCount; i++)
            notCaught[(i * SliceCount) / caughtCount] = false;

        int turn = UnityEngine.Random.Range(0, SliceCount);
        if (turn > 0)
        {
            bool[] shifted = new bool[SliceCount];
            for (int i = 0; i < SliceCount; i++)
                shifted[(i + turn) % SliceCount] = notCaught[i];

            for (int i = 0; i < SliceCount; i++)
                notCaught[i] = shifted[i];
        }

        RebuildSlices();
    }

    private void RebuildSlices()
    {
        for (int i = wheel.childCount - 1; i >= 0; i--)
            Destroy(wheel.GetChild(i).gameObject);

        for (int i = 0; i < SliceCount; i++)
        {
            bool safe = notCaught[i];
            Sprite art = safe ? notCaughtSlice : caughtSlice;

            Image slice = CreateImage("Slice " + i, wheel, art != null ? art : CircleSprite());
            RectTransform sliceRect = slice.rectTransform;
            sliceRect.sizeDelta = new Vector2(640f, 640f);
            slice.raycastTarget = false;

            if (art != null)
            {
                slice.color = Color.white;
                slice.type = Image.Type.Simple;
                sliceRect.localEulerAngles = new Vector3(0f, 0f, -i * SliceAngle);
            }
            else
            {
                slice.color = safe
                    ? new Color(0.22f, 0.78f, 0.32f, 1f)
                    : new Color(0.86f, 0.16f, 0.18f, 1f);
                slice.type = Image.Type.Filled;
                slice.fillMethod = Image.FillMethod.Radial360;
                slice.fillOrigin = (int)Image.Origin360.Top;
                slice.fillClockwise = true;
                slice.fillAmount = 1f / SliceCount + 0.004f;
                sliceRect.localEulerAngles = new Vector3(0f, 0f, -(i * SliceAngle - SliceAngle * 0.5f));
            }
        }
    }

    private void Build()
    {
        RectTransform root = CreateRect("Wheel", transform);
        root.anchoredPosition = new Vector2(0f, 24f);
        root.sizeDelta = new Vector2(700f, 700f);

        Image backing = CreateImage("Rim", root, CircleSprite());
        backing.rectTransform.sizeDelta = new Vector2(700f, 700f);
        backing.color = new Color(0.96f, 0.86f, 0.42f, 1f);
        backing.raycastTarget = true;

        wheel = CreateRect("Slices", root);
        wheel.sizeDelta = new Vector2(640f, 640f);

        Image hub = CreateImage("Hub", root, CircleSprite());
        hub.rectTransform.sizeDelta = new Vector2(150f, 150f);
        hub.color = new Color(0.98f, 0.94f, 0.82f, 1f);
        hub.raycastTarget = false;

        pointer = CreateRect("Pointer", transform);
        pointer.pivot = new Vector2(0.5f, 1f);
        pointer.sizeDelta = new Vector2(46f, 72f);
        pointer.anchoredPosition = new Vector2(0f, 412f);
        Image pointerImage = pointer.gameObject.AddComponent<Image>();
        pointerImage.sprite = TriangleSprite();
        pointerImage.color = new Color(0.98f, 0.9f, 0.38f, 1f);
        pointerImage.raycastTarget = false;

        resultLabel = CreateLabel(transform, "Result", string.Empty, 52, new Vector2(0f, -400f), new Vector2(800f, 80f));

        spinButton = root.gameObject.AddComponent<Button>();
        spinButton.targetGraphic = backing;
        spinButton.transition = Selectable.Transition.None;
        spinButton.onClick.AddListener(Spin);
    }

    private static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, float size, Vector2 position, Vector2 sizeDelta)
    {
        RectTransform rect = CreateRect(name, parent);
        rect.anchoredPosition = position;
        rect.sizeDelta = sizeDelta;

        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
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
        return image;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject item = new GameObject(name, typeof(RectTransform));
        item.layer = 5;
        RectTransform rect = item.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        return rect;
    }

    private static Sprite circleSprite;
    private static Sprite triangleSprite;

    private static Sprite CircleSprite()
    {
        if (circleSprite == null)
            circleSprite = CreateCircle(256);

        return circleSprite;
    }

    private static Sprite TriangleSprite()
    {
        if (triangleSprite != null)
            return triangleSprite;

        const int width = 32;
        const int height = 48;
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.HideAndDontSave;
        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            float half = (width * 0.5f) * (y / (float)(height - 1));
            for (int x = 0; x < width; x++)
            {
                float distance = Mathf.Abs(x + 0.5f - width * 0.5f);
                float alpha = Mathf.Clamp01(half - distance + 0.5f);
                pixels[y * width + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        triangleSprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 1f), 100f);
        triangleSprite.hideFlags = HideFlags.HideAndDontSave;
        return triangleSprite;
    }

    private static Sprite CreateCircle(int size)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.hideFlags = HideFlags.HideAndDontSave;
        Color[] pixels = new Color[size * size];
        float radius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius));
                pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(radius - distance));
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }
}
