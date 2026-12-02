using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Tracks")]
    public AudioClip main;
    public AudioClip countdown;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    private void Start() 
    { 
        PlayMain(); 
    }

    public void PlayMain() { PlayTrack(main); }

    public void PlayCountdown() { PlayTrack(countdown); }

    // Switch to a different track
    private void PlayTrack(AudioClip clip)
    {
        if (clip == null) return;
        if (audioSource.clip == clip && audioSource.isPlaying)return;

        audioSource.clip = clip;
        audioSource.loop = false;
        audioSource.Play();
    }

    public void StopMusic() { audioSource.Stop(); }
}
