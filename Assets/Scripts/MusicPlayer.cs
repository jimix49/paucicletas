using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    const string MutedKey = "MusicMuted";

    static MusicPlayer instance;

    AudioSource source;
    AudioClip next;
    float nextVolume;
    float targetVolume;
    float fadeSpeed = 2f;

    public static bool Muted
    {
        get => PlayerPrefs.GetInt(MutedKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(MutedKey, value ? 1 : 0);
            PlayerPrefs.Save();
            if (instance != null) instance.source.mute = value;
        }
    }

    public static void Play(AudioClip clip, float volume, float fadeSeconds)
    {
        if (instance == null)
        {
            var go = new GameObject("Music Player");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<MusicPlayer>();
            instance.source = go.AddComponent<AudioSource>();
            instance.source.loop = true;
            instance.source.playOnAwake = false;
            instance.source.volume = 0f;
            instance.source.mute = Muted;
        }
        instance.Switch(clip, volume, fadeSeconds);
    }

    void Switch(AudioClip clip, float volume, float fadeSeconds)
    {
        fadeSpeed = 1f / Mathf.Max(0.01f, fadeSeconds);

        if (clip != null && source.clip == clip && source.isPlaying)
        {
            next = null;
            targetVolume = volume;
            return;
        }

        next = clip;
        nextVolume = volume;
        targetVolume = 0f;
    }

    void Update()
    {
        source.volume = Mathf.MoveTowards(source.volume, targetVolume, fadeSpeed * Time.unscaledDeltaTime);

        if (next != null && source.volume <= 0f)
        {
            source.clip = next;
            source.Play();
            targetVolume = nextVolume;
            next = null;
        }
    }
}
