using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameAudio : MonoBehaviour
{
    public const string MasterVolume = "MasterVolume";
    public const string MusicVolume = "MusicVolume";
    public const string SfxVolume = "SfxVolume";

    private const float DefaultVolume = 0.8f;
    private const float MusicFadeDuration = 1.8f;

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private AudioClip sceneMusic;

    private static GameAudio instance;
    private AudioSource musicSource;
    private Scene musicScene;

    public static AudioMixerGroup Music => instance != null ? instance.musicGroup : null;
    public static AudioMixerGroup Sfx => instance != null ? instance.sfxGroup : null;

    private void Awake()
    {
        Scene scene = gameObject.scene;
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            ApplyAll();
            SceneManager.sceneLoaded += OnSceneLoaded;
            RouteSceneAudio();
        }
        else
        {
            Destroy(gameObject);
        }

        instance.PlaySceneMusic(scene, sceneMusic);
    }

    private void OnDestroy()
    {
        if (instance != this)
            return;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        instance = null;
    }

    public static void SetMaster(float linear)
    {
        Set(MasterVolume, linear);
    }

    public static void SetMusic(float linear)
    {
        Set(MusicVolume, linear);
    }

    public static void SetSfx(float linear)
    {
        Set(SfxVolume, linear);
    }

    public static float GetMaster()
    {
        return Get(MasterVolume);
    }

    public static float GetMusic()
    {
        return Get(MusicVolume);
    }

    public static float GetSfx()
    {
        return Get(SfxVolume);
    }

    public static void FadeOutMusic(float duration)
    {
        if (instance == null || instance.musicSource == null)
            return;

        AudioSource source = instance.musicSource;
        instance.musicSource = null;
        source.DOKill();
        source.DOFade(0f, duration)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(instance.gameObject)
            .OnComplete(() => Destroy(source));
    }

    private static void Set(string parameter, float linear)
    {
        linear = Mathf.Clamp01(linear);
        PlayerPrefs.SetFloat(parameter, linear);
        instance?.Apply(parameter, linear);
    }

    private static float Get(string parameter)
    {
        return PlayerPrefs.GetFloat(parameter, DefaultVolume);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAll();
        RouteSceneAudio();

        if (mode == LoadSceneMode.Single && scene != musicScene)
            FadeOutMusic(MusicFadeDuration);
    }

    private void PlaySceneMusic(Scene scene, AudioClip clip)
    {
        musicScene = scene;
        if (musicSource != null && musicSource.clip == clip)
            return;

        FadeOutMusic(MusicFadeDuration);
        if (clip == null)
            return;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.outputAudioMixerGroup = musicGroup;
        musicSource.volume = 0f;
        musicSource.Play();
        musicSource.DOFade(1f, MusicFadeDuration)
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void ApplyAll()
    {
        Apply(MasterVolume, Get(MasterVolume));
        Apply(MusicVolume, Get(MusicVolume));
        Apply(SfxVolume, Get(SfxVolume));
    }

    private void Apply(string parameter, float linear)
    {
        if (mixer == null)
            return;

        mixer.SetFloat(parameter, LinearToDecibels(linear));
    }

    private void RouteSceneAudio()
    {
        AudioSource[] sources = FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        for (int i = 0; i < sources.Length; i++)
        {
            AudioSource source = sources[i];
            if (source.outputAudioMixerGroup != null)
                continue;

            bool music = source.gameObject.name.IndexOf("music", StringComparison.OrdinalIgnoreCase) >= 0;
            source.outputAudioMixerGroup = music ? musicGroup : sfxGroup;
        }
    }

    private static float LinearToDecibels(float linear)
    {
        if (linear <= 0.0001f)
            return -80f;

        return Mathf.Log10(linear) * 20f;
    }
}
