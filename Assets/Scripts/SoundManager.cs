using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    public AudioClip deathSound;
    public AudioClip collectLifeSound;
    public AudioClip jumpSound;
    [Range(0f, 1f)] public float volume = 0.7f;

    private AudioSource audioSource;
    private bool deathPlayed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.Stop();
        audioSource.clip = null;
        audioSource.spatialBlend = 0f;
    }

    public void PlayDeath()
    {
        if (deathPlayed) return;
        deathPlayed = true;
        if (audioSource != null) audioSource.Stop();
        Play(deathSound);
    }
    public void PlayCollectLife() => Play(collectLifeSound);
    public void PlayJump() => Play(jumpSound);

    private void Play(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip, volume);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
