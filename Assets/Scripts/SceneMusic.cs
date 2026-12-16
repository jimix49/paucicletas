using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    public AudioClip track;
    [Range(0f, 1f)] public float volume = 1f;
    public float fadeSeconds = 0.5f;

    void Start()
    {
        MusicPlayer.Play(track, volume, fadeSeconds);
    }
}
