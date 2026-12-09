using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameSettingsSO _settings;
    [SerializeField] private SessionController _sessionController;
    [SerializeField] private TMP_InputField _joinIpInput;
    [SerializeField] private TMP_Text _statusText;

    private void OnEnable()
    {
        if (_sessionController == null)
            _sessionController = FindFirstObjectByType<SessionController>();
        if (_settings != null)
        {
            _settings.Load();
            if (_joinIpInput != null)
                _joinIpInput.SetTextWithoutNotify(_settings.DefaultIpAdress);
        }
        if (_sessionController != null)
            _sessionController.OnStatusChanged += HandleStatusChanged;
    }
    private void OnDisable()
    {
        if (_sessionController != null)
            _sessionController.OnStatusChanged -= HandleStatusChanged;
    }

    public void Host()
    {
        ResolveController()?.HostSession();
    }
    public void Join()
    {
        SessionController controller = ResolveController();
        if (controller == null) return;
        string ip = _joinIpInput != null ? _joinIpInput.text.Trim() : string.Empty;
        if (string.IsNullOrWhiteSpace(ip) && _settings != null)
            ip = _settings.DefaultIpAdress;

        controller.JoinSession(ip); 
    }
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    #region Helpers
    private void HandleStatusChanged(string status)
    {
        if (_statusText != null)
            _statusText.text = status;
    }
    private SessionController ResolveController()
    {
        if (_sessionController == null)
            _sessionController = FindFirstObjectByType<SessionController>();
        return _sessionController;
    }
    #endregion
}