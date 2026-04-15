using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Music Tracks")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = musicVolume;
        audioSource.loop = true;

        PlayMenuMusic();
    }

    public void PlayMenuMusic()
    {
        if (menuMusic != null)
        {
            audioSource.clip = menuMusic;
            audioSource.Play();
            Debug.Log("Menu music started");
        }
    }

    public void StartGameplayMusic()
    {
        if (gameplayMusic != null)
        {
            audioSource.clip = gameplayMusic;
            audioSource.Play();
            Debug.Log("Gameplay music started");
        }
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        audioSource.volume = musicVolume;
    }
}