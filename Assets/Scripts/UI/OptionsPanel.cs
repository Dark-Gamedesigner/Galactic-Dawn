using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsPanel : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameSettingsSO _settings;

    [Header("UI Controls")]
    [SerializeField] private TMP_InputField _defaultIpInput;
    [SerializeField] private Slider _masterVolumeSlider;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Slider _soundVolumeSlider;

    private void OnEnable()
    {
        if (_settings == null) return;

        _settings.Load();

        if (_defaultIpInput != null)
            _defaultIpInput.SetTextWithoutNotify(_settings.DefaultIpAdress);
        if (_masterVolumeSlider != null)
            _masterVolumeSlider.SetValueWithoutNotify(_settings.MasterVolume);
        if (_musicVolumeSlider != null)
            _musicVolumeSlider.SetValueWithoutNotify(_settings.MusicVolume);
        if (_soundVolumeSlider != null)
            _soundVolumeSlider.SetValueWithoutNotify(_settings.SoundVolume);
    }

    public void SaveAndClose()
    {
        if (_settings != null)
            _settings.Save();
        gameObject.SetActive(false);
    }
}
