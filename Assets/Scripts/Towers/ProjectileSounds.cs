using UnityEngine;

public class ProjectileSounds : MonoBehaviour
{
    [Header("Projectile Sound Effects")]
    public AudioClip flyingSound;

    private AudioSource audioSource;

    void Start()
    {
        if (flyingSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = 0.5f;
            audioSource.spatialBlend = 0f;
            audioSource.loop = true;
            audioSource.clip = flyingSound;
            audioSource.Play();
        }
    }
}