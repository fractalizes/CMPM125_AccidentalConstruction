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
    public AudioClip constrain;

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

    public void PlayConstrain()
    {
        PlaySFX(constrain);
    }

    public void PlayBlockLand() // block land. Called from BlockFall
    {
        PlaySFX(land);
    }

    public void PlaySpawn() // block spawn. called from BlockSpawn
    {
        PlaySFX(spawn);
    }

    public void PlayCrush() // block or enemy destroyed. called from Enemy_Chomper
    {
        PlaySFX(crush);
        PlaySFX(destroy1);
    }

    public void PlayClang() // unused
    {
        PlaySFX(clang);
    }
}