using UnityEngine;

public class TowerSounds : MonoBehaviour
{
    [Header("Tower Sound Effects")]
    public AudioClip fireSound;
    public AudioClip hitSound;

    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float soundVolume = 0.3f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.volume = soundVolume;
        audioSource.loop = false;
    }

    public void PlayFireSound()
    {
        if (fireSound != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }

    public void PlayHitSound()
    {
        if (hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }

    public void SetSoundVolume(float volume)
    {
        soundVolume = Mathf.Clamp01(volume);
        audioSource.volume = soundVolume;
    }
}