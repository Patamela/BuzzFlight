
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UISettings : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Percentage Texts")]
    [SerializeField] private TextMeshProUGUI masterPercentageText;
    [SerializeField] private TextMeshProUGUI musicPercentageText;
    [SerializeField] private TextMeshProUGUI sfxPercentageText;

    // PlayerPrefs Keys
    private const string MASTER_VOLUME = "MasterVolume";
    private const string MUSIC_VOLUME = "MusicVolume";
    private const string SFX_VOLUME = "SFXVolume";

    private void Start()
    {
        LoadSettings();
        ConfigureListeners();
    }

    /// <summary>
    /// Loads the saved volume settings from PlayerPrefs and applies them to the sliders and AudioManager.
    /// </summary>
    private void LoadSettings()
    {
        float master = PlayerPrefs.GetFloat(MASTER_VOLUME, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_VOLUME, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_VOLUME, 1f);

        // Update sliders without invoking events
        masterSlider.SetValueWithoutNotify(master);
        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        // Apply volumes to Audio Mixer
        AudioManager.Instance.SetMasterVolume(master);
        AudioManager.Instance.SetMusicVolume(music);
        AudioManager.Instance.SetSFXVolume(sfx);

        // Update percentage texts
        UpdatePercentages();
    }

    /// <summary>
    /// Configures the listeners for the sliders to handle volume changes.
    /// </summary>
    private void ConfigureListeners()
    {
        masterSlider.onValueChanged.AddListener(MasterChanges);
        musicSlider.onValueChanged.AddListener(MusicChanges);
        sfxSlider.onValueChanged.AddListener(SFXChanges);
    }

    /// <summary>
    /// Updates the volume settings when the master slider is changed.
    /// </summary>
    /// <param name="volume">The new volume level.</param>
    public void MasterChanges(float volume)
    {
        AudioManager.Instance.SetMasterVolume(volume);
        SaveVolume(MASTER_VOLUME, volume);
        UpdatePercentage(masterPercentageText, volume);
    }

    /// <summary>
    /// Updates the volume settings when the music slider is changed.
    /// </summary>
    /// <param name="volume"></param>
    public void MusicChanges(float volume)
    {
        AudioManager.Instance.SetMusicVolume(volume);
        SaveVolume(MUSIC_VOLUME, volume);
        UpdatePercentage(musicPercentageText, volume);
    }

    /// <summary>
    /// Updates the volume settings when the SFX slider is changed.
    /// </summary>
    /// <param name="volume"></param>
    public void SFXChanges(float volume)
    {
        AudioManager.Instance.SetSFXVolume(volume);
        SaveVolume(SFX_VOLUME, volume);
        UpdatePercentage(sfxPercentageText, volume);
    }

    /// <summary>
    /// Saves the volume setting to PlayerPrefs.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="volume"></param>
    private void SaveVolume(string key, float volume)
    {
        PlayerPrefs.SetFloat(key, volume);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Updates the percentage text for each volume slider.
    /// </summary>  
    private void UpdatePercentages()
    {
        UpdatePercentage(masterPercentageText, masterSlider.value);
        UpdatePercentage(musicPercentageText, musicSlider.value);
        UpdatePercentage(sfxPercentageText, sfxSlider.value);
    }

    /// <summary>
    /// Updates the percentage text for a given slider value.
    /// </summary>
    /// <param name="text"></param>
    /// <param name="value"></param>
    private void UpdatePercentage(TextMeshProUGUI text, float value)
    {
        if (text == null) return;

        int percentage = Mathf.RoundToInt(value * 100f);
        text.text = $"{percentage}%";
    }

    /// <summary>
    /// Closes the settings menu and returns to the previous scene.
    /// </summary>
    public void Back()
    {
        SceneManager.UnloadSceneAsync("Settings");
    }
}
