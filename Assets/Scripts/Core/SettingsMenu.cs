using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    public GameObject panel;
    public Slider volumeSlider;
    public Slider sensitivitySlider;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown languageDropdown;

    void Start()
    {
        float vol = PlayerPrefs.GetFloat("volume", 1f);
        float sens = PlayerPrefs.GetFloat("mouseSensitivity", 3f);
        int quality = PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel());
        int lang = PlayerPrefs.GetInt("language", 0);

        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        sensitivitySlider.minValue = 1f;
        sensitivitySlider.maxValue = 8f;

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(new List<string> { "English", "Français" });

        volumeSlider.SetValueWithoutNotify(vol);
        sensitivitySlider.SetValueWithoutNotify(sens);
        qualityDropdown.SetValueWithoutNotify(quality);
        languageDropdown.SetValueWithoutNotify(lang);

        volumeSlider.onValueChanged.AddListener(SetVolume);
        sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        qualityDropdown.onValueChanged.AddListener(SetQuality);
        languageDropdown.onValueChanged.AddListener(SetLanguage);

        AudioListener.volume = vol;
        QualitySettings.SetQualityLevel(quality);
        panel.SetActive(false);
    }

    public void Open() { panel.SetActive(true); }

    public void Close()
    {
        PlayerPrefs.Save();
        panel.SetActive(false);
    }

    void SetVolume(float v) { AudioListener.volume = v; PlayerPrefs.SetFloat("volume", v); }
    void SetSensitivity(float v) { PlayerPrefs.SetFloat("mouseSensitivity", v); }
    void SetQuality(int i) { QualitySettings.SetQualityLevel(i); PlayerPrefs.SetInt("quality", i); }
    void SetLanguage(int i) { PlayerPrefs.SetInt("language", i); }
}