using System.IO;
using System.Text;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    private const float IntroDrop = 56f;
    private const float IntroDuration = 0.5f;
    private const float IntroStagger = 0.08f;
    private const float ExitDuration = 0.28f;
    private const float MusicFadeIn = 1.8f;

    [SerializeField] private string gameSceneName = "RoxiTest";
    [SerializeField] private RectTransform title;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject settingsPanel;

    private Sequence transition;
    private AudioSource musicSource;
    private bool isTransitioning;
    private bool settingsOpen;

    private void Awake()
    {
        if (title == null)
        {
            Transform titleTransform = transform.Find("Title");
            if (titleTransform != null)
                title = titleTransform as RectTransform;
        }

        if (playButton == null)
            playButton = FindButton("Play");

        if (settingsButton == null)
            settingsButton = FindButton("Settings");

        if (quitButton == null)
            quitButton = FindButton("Quit");

        PrepareButton(playButton, Play);
        PrepareButton(settingsButton, OpenSettings);
        PrepareButton(quitButton, Quit);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        SetupMusic();
    }

    private void Start()
    {
        PlayIntro();
    }

    private void OnDestroy()
    {
        transition?.Kill();
        musicSource?.DOKill();
    }

    public void Play()
    {
        if (isTransitioning || string.IsNullOrEmpty(gameSceneName))
        {
            if (string.IsNullOrEmpty(gameSceneName))
                Debug.LogWarning("Main menu has no game scene assigned.");

            return;
        }

        PlayExit(() => SceneManager.LoadScene(gameSceneName));
    }

    public void OpenSettings()
    {
        if (isTransitioning)
            return;

        if (settingsPanel == null)
        {
            if (settingsButton != null)
            {
                settingsButton.transform.DOKill();
                settingsButton.transform
                    .DOPunchScale(new Vector3(0.08f, 0.08f, 0f), 0.28f, 7, 0.6f)
                    .SetUpdate(true);
            }

            Debug.LogWarning("Main menu has no settings panel assigned.");
            return;
        }

        if (settingsOpen)
            CloseSettings();
        else
            ShowSettings();
    }

    public void CloseSettings()
    {
        if (isTransitioning || settingsPanel == null || !settingsOpen)
            return;

        HideSettings();
    }

    public void Quit()
    {
        if (isTransitioning)
            return;

        PlayExit(QuitGame);
    }

    private void PrepareButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null)
            return;

        button.onClick.AddListener(action);

        if (button.GetComponent<MenuButtonAnimator>() == null)
            button.gameObject.AddComponent<MenuButtonAnimator>();

        CanvasGroup group = GetOrAddCanvasGroup(button.gameObject);
        group.alpha = 0f;
        button.interactable = false;
    }

    private void PlayIntro()
    {
        transition?.Kill();
        transition = DOTween.Sequence().SetUpdate(true);

        if (title != null)
        {
            Vector2 rest = title.anchoredPosition;
            title.anchoredPosition = rest + new Vector2(0f, IntroDrop);
            title.localScale = Vector3.one * 0.82f;

            Image titleImage = title.GetComponent<Image>();
            if (titleImage != null)
            {
                Color color = titleImage.color;
                float alpha = color.a;
                color.a = 0f;
                titleImage.color = color;
                transition.Insert(0f, titleImage.DOFade(alpha, 0.4f));
            }

            transition.Insert(0f, title.DOAnchorPos(rest, 0.6f).SetEase(Ease.OutCubic));
            transition.Insert(0f, title.DOScale(1f, 0.6f).SetEase(Ease.OutBack));
        }

        Button[] buttons = { playButton, settingsButton, quitButton };
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            if (button == null)
                continue;

            RectTransform rect = button.transform as RectTransform;
            Vector2 rest = rect.anchoredPosition;
            rect.anchoredPosition = rest + new Vector2(0f, -IntroDrop);

            float delay = 0.12f + i * IntroStagger;
            CanvasGroup group = GetOrAddCanvasGroup(button.gameObject);

            transition.Insert(delay, rect.DOAnchorPos(rest, IntroDuration).SetEase(Ease.OutCubic));
            transition.Insert(delay, group.DOFade(1f, IntroDuration * 0.75f));
        }

        if (musicSource != null)
        {
            musicSource.volume = 0f;
            musicSource.Play();
            musicSource.DOFade(1f, MusicFadeIn).SetEase(Ease.InOutQuad).SetUpdate(true);
        }

        transition.OnComplete(() => SetButtonsInteractable(true));
    }

    private void PlayExit(TweenCallback onComplete)
    {
        isTransitioning = true;
        SetButtonsInteractable(false);
        StopButtonAnimators();

        transition?.Kill();
        CloseSettingsImmediate();
        transition = DOTween.Sequence().SetUpdate(true);

        if (title != null)
        {
            transition.Insert(0f, title.DOAnchorPosY(title.anchoredPosition.y + 40f, ExitDuration).SetEase(Ease.InCubic));
            transition.Insert(0f, title.DOScale(0.86f, ExitDuration).SetEase(Ease.InBack));

            Image titleImage = title.GetComponent<Image>();
            if (titleImage != null)
                transition.Insert(0f, titleImage.DOFade(0f, ExitDuration));
        }

        Button[] buttons = { playButton, settingsButton, quitButton };
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            if (button == null)
                continue;

            RectTransform rect = button.transform as RectTransform;
            CanvasGroup group = GetOrAddCanvasGroup(button.gameObject);
            float delay = i * 0.04f;

            transition.Insert(delay, rect.DOAnchorPosY(rect.anchoredPosition.y - 36f, ExitDuration).SetEase(Ease.InCubic));
            transition.Insert(delay, rect.DOScale(0.9f, ExitDuration).SetEase(Ease.InCubic));
            transition.Insert(delay, group.DOFade(0f, ExitDuration * 0.85f));
        }

        if (musicSource != null)
        {
            musicSource.DOKill();
            transition.Insert(0f, musicSource.DOFade(0f, ExitDuration));
        }

        transition.OnComplete(onComplete);
    }

    private void ShowSettings()
    {
        settingsOpen = true;
        settingsPanel.SetActive(true);

        CanvasGroup group = GetOrAddCanvasGroup(settingsPanel);
        group.alpha = 0f;
        RectTransform card = SettingsCard();

        if (card != null)
            card.localScale = Vector3.one * 0.86f;

        transition?.Kill();
        transition = DOTween.Sequence().SetUpdate(true);
        transition.Join(group.DOFade(1f, 0.22f));

        if (card != null)
            transition.Join(card.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
    }

    private void HideSettings()
    {
        settingsOpen = false;

        CanvasGroup group = GetOrAddCanvasGroup(settingsPanel);
        RectTransform card = SettingsCard();

        transition?.Kill();
        transition = DOTween.Sequence().SetUpdate(true);
        transition.Join(group.DOFade(0f, 0.16f));

        if (card != null)
            transition.Join(card.DOScale(0.86f, 0.2f).SetEase(Ease.InBack));

        transition.OnComplete(() =>
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        });
    }

    private void CloseSettingsImmediate()
    {
        settingsOpen = false;

        if (settingsPanel == null)
            return;

        settingsPanel.transform.DOKill();
        Transform card = settingsPanel.transform.Find("Card");
        if (card != null)
            card.DOKill();

        CanvasGroup group = settingsPanel.GetComponent<CanvasGroup>();
        if (group != null)
            group.DOKill();

        settingsPanel.SetActive(false);
    }

    private RectTransform SettingsCard()
    {
        if (settingsPanel == null)
            return null;

        Transform card = settingsPanel.transform.Find("Card");
        if (card != null)
            return card as RectTransform;

        return settingsPanel.transform as RectTransform;
    }

    private void StopButtonAnimators()
    {
        Button[] buttons = { playButton, settingsButton, quitButton };

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null)
                continue;

            MenuButtonAnimator animator = buttons[i].GetComponent<MenuButtonAnimator>();
            if (animator != null)
                animator.Stop();
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (playButton != null)
            playButton.interactable = interactable;

        if (settingsButton != null)
            settingsButton.interactable = interactable;

        if (quitButton != null)
            quitButton.interactable = interactable;
    }

    private static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetupMusic()
    {
        AudioClip clip = LoadPcmWav(Path.Combine(Application.dataPath, "Music", "MainMenu1_fixed.wav"));
        if (clip == null)
            return;

        GameObject musicObject = new GameObject("Music");
        musicObject.transform.SetParent(transform, false);
        musicSource = musicObject.AddComponent<AudioSource>();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;
        musicSource.volume = 0f;

        if (GameAudio.Music != null)
            musicSource.outputAudioMixerGroup = GameAudio.Music;
    }

    private static AudioClip LoadPcmWav(string path)
    {
        if (!File.Exists(path))
            return null;

        byte[] wav = File.ReadAllBytes(path);
        if (wav.Length < 44)
            return null;

        int channels = 0;
        int sampleRate = 0;
        int bits = 0;
        int dataOffset = -1;
        int dataSize = 0;
        int pos = 12;

        while (pos + 8 <= wav.Length)
        {
            string chunkId = Encoding.ASCII.GetString(wav, pos, 4);
            int chunkSize = System.BitConverter.ToInt32(wav, pos + 4);
            int chunkData = pos + 8;

            if (chunkId == "fmt " && chunkData + 16 <= wav.Length)
            {
                channels = System.BitConverter.ToInt16(wav, chunkData + 2);
                sampleRate = System.BitConverter.ToInt32(wav, chunkData + 4);
                bits = System.BitConverter.ToInt16(wav, chunkData + 14);
            }
            else if (chunkId == "data")
            {
                dataOffset = chunkData;
                dataSize = Mathf.Min(chunkSize, wav.Length - chunkData);
                break;
            }

            pos = chunkData + chunkSize + (chunkSize & 1);
        }

        if (dataOffset < 0 || channels <= 0 || sampleRate <= 0 || bits != 16)
            return null;

        int sampleCount = dataSize / 2;
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
            samples[i] = System.BitConverter.ToInt16(wav, dataOffset + i * 2) / 32768f;

        AudioClip clip = AudioClip.Create("MainMenu1_fixed", sampleCount / channels, channels, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private Button FindButton(string objectName)
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i].gameObject.name == objectName)
                return buttons[i];
        }

        return null;
    }

    private static CanvasGroup GetOrAddCanvasGroup(GameObject target)
    {
        CanvasGroup group = target.GetComponent<CanvasGroup>();
        if (group == null)
            group = target.AddComponent<CanvasGroup>();

        return group;
    }
}
