using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameAudio : MonoBehaviour
{
    public const string MasterVolume = "MasterVolume";
    public const string MusicVolume = "MusicVolume";
    public const string SfxVolume = "SfxVolume";

    private const float DefaultVolume = 0.8f;

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    private static GameAudio instance;

    public static AudioMixerGroup Music => instance != null ? instance.musicGroup : null;
    public static AudioMixerGroup Sfx => instance != null ? instance.sfxGroup : null;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        ApplyAll();
        SceneManager.sceneLoaded += OnSceneLoaded;
        RouteSceneAudio();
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
