using System;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName ="GameSettings",menuName = "Scriptable Objects/Game Settings")]
public class GameSettingsSO : ScriptableObject
{
    private const string DefaultIpKey = "Settings_DefaultIp";
    private const string MasterVolKey = "Settings_MasterVolume";
    private const string MusicVolKey = "Settings_MusicVolume";
    private const string SoundVolKey = "Settings_SoundVolume";

    [Header("Network")]
    [SerializeField] private string _defaultIpAdress = "127.0.0.1";

    [Header("Audio")]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private string _masterVolumeParam = "MasterVolume";
    [SerializeField] private string _musicVolumeParam = "MusicVolume";
    [SerializeField] private string _soundVolumeParam = "SoundVolume";
    [Range(0f,1f)][SerializeField] private float _masterVolume = 0.8f;
    [Range(0f,1f)][SerializeField] private float _musicVolume = 0.8f;
    [Range(0f,1f)][SerializeField] private float _soundVolume = 0.8f;

    public event Action OnSettingsChanged;

    public string DefaultIpAdress
    {
        get => _defaultIpAdress;
        set
        {
            string cleaned = string.IsNullOrWhiteSpace(value) ? "127.0.0.1" : value.Trim();
            if (_defaultIpAdress == cleaned) return;
            _defaultIpAdress = cleaned;
            ApplyAndNotify();
        }
    }

    public float MasterVolume { get => _masterVolume; set => SetVolume(ref _masterVolume, value); }
    public float MusicVolume { get => _musicVolume; set => SetVolume(ref _musicVolume, value); }
    public float SoundVolume { get => _soundVolume; set => SetVolume(ref _soundVolume, value); }

    private void OnValidate()
    {
        _masterVolume = Mathf.Clamp01(_masterVolume);
        _musicVolume = Mathf.Clamp01(_musicVolume);
        _soundVolume = Mathf.Clamp01(_soundVolume);
        if (string.IsNullOrWhiteSpace(_defaultIpAdress))
            _defaultIpAdress = "127.0.0.1";
        ApplyAudio();
    }

    public void Load()
    {
        _defaultIpAdress = PlayerPrefs.GetString(DefaultIpKey, _defaultIpAdress);
        _masterVolume = PlayerPrefs.GetFloat(MasterVolKey, _masterVolume);
        _musicVolume = PlayerPrefs.GetFloat(MusicVolKey, _musicVolume);
        _soundVolume = PlayerPrefs.GetFloat(SoundVolKey, _soundVolume);

        ApplyAndNotify();
    }

    public void Save()
    {
        PlayerPrefs.SetString(DefaultIpKey, _defaultIpAdress);
        PlayerPrefs.SetFloat(MasterVolKey, _masterVolume);
        PlayerPrefs.SetFloat(MusicVolKey, _musicVolume);
        PlayerPrefs.SetFloat(SoundVolKey, _soundVolume);
        PlayerPrefs.Save();
    }
    private void ApplyAudio()
    {
        SetMixerVolume(_masterVolumeParam, _masterVolume);
        SetMixerVolume(_musicVolumeParam, _musicVolume);
        SetMixerVolume(_soundVolumeParam, _soundVolume);
    }
    private void SetVolume(ref float target, float value)
    {
        float clamped = Mathf.Clamp01(value);
        if (Mathf.Approximately(target, clamped)) return;
        target = clamped;
        ApplyAndNotify();
    }

    private void ApplyAndNotify()
    {
        ApplyAudio();
        OnSettingsChanged?.Invoke();
    }
    private void SetMixerVolume(string exposedParam, float linearValue)
    {
        if (_audioMixer == null || string.IsNullOrWhiteSpace(exposedParam)) return;
        float db = linearValue >= 0.001f ? Mathf.Log10(linearValue) * 20f : -80f;
        _audioMixer.SetFloat(exposedParam, db);
    }
}