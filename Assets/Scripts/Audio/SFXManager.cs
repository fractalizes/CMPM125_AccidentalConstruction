using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Sound Effects")]
    public AudioClip clang;
    public AudioClip crush;
    public AudioClip land;
    public AudioClip spawn;
    public AudioClip destroy1;
    public AudioClip destroy2;

    void Awake()
    {
        Instance = this;
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        audioSource.PlayOneShot(clip);
    }

    public void PlayBlockLand()
    {
        PlaySFX(land);
    }

    public void PlayCrush()
    {
        PlaySFX(crush);
        PlaySFX(destroy1);
    }

    public void PlayClang() // enemy die
    {
        PlaySFX(clang);
    }
}