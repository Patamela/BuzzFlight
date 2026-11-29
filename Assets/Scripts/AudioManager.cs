
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigureAudio();
    }

    /// <summary>
    /// Configures the audio settings for the AudioManager, 
    /// including setting up the music source and playing the background music if available.    
    /// </summary>
    private void ConfigureAudio()
    {
        musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.outputAudioMixerGroup = musicGroup;
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    
    /// <summary>
    /// Changes the currently playing music to a new AudioClip.
    /// </summary>
    /// <param name="newMusic"></param>
    public void ChangeMusic(AudioClip newMusic)
    {
        if (newMusic == null || musicSource.clip == newMusic)
            return;

        musicSource.Stop();
        musicSource.clip = newMusic;
        musicSource.Play();
    }

    /// <summary>
    /// Pauses the currently playing music.
    /// </summary>
    public void PauseMusic()
    {
        musicSource.Pause();
    }

    /// <summary>
    /// Resumes the currently paused music.
    /// </summary>
    public void ResumeMusic()
    {   
        if (musicSource == null) return;
        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    // VOLUME SETTINGS

    public void SetMasterVolume(float volume)
    {
        audioMixer.SetFloat("MasterVolume", ConvertVolume(volume));
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", ConvertVolume(volume));
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", ConvertVolume(volume));
    }

    private float ConvertVolume(float volume)
    {
        return volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;
    }

    // AUDIO MIXER GROUPS
    public AudioMixerGroup MusicGroup => musicGroup;
    public AudioMixerGroup SFXGroup => sfxGroup;
}
