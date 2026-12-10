using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPlayerPanel : MonoBehaviour
{
    #region Fields

    [Header("Slot UI")]
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private Image _shipImage;
    [SerializeField] private Button _readyButton;
    [SerializeField] private TMP_Text _readyButtonLabel;

    [Header("Visuals")]
    [SerializeField] private string _emptySlotName = "Open Slot";
    [SerializeField] private string _emptySlotStatus = "Waiting...";
    [SerializeField] private Color _readyColor = new Color();
    [SerializeField] private Color _notReadyColor = new Color();
    [SerializeField] private Color _emptyColor = new Color();

    public event Action OnReadyClicked;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        if (_readyButton != null)
            _readyButton.onClick.AddListener(HandleReadyButtonClicked);
    }

    private void OnDestroy()
    {
        if (_readyButton != null)
            _readyButton.onClick.RemoveListener(HandleReadyButtonClicked);
    }

    #endregion

    #region Public Slot API

    public void SetEmpty(int slotIndex)
    {
        if (_nameText != null)
            _nameText.text = $"{_emptySlotName} {slotIndex + 1}";

        if (_statusText != null)
            _statusText.text = _emptySlotStatus;

        if (_shipImage != null)
            _shipImage.color = _emptyColor;

        if (_readyButton != null)
            _readyButton.gameObject.SetActive(false);
    }

    public void SetOccupied(string playerLabel, bool isReady, bool isLocalPlayer)
    {
        if (_nameText != null)
            _nameText.text = playerLabel;

        if (_statusText != null)
        {
            _statusText.text = isReady ? "READY" : "NOT READY";
            _statusText.color = isReady ? _readyColor : _notReadyColor;
        }

        if (_shipImage != null)
            _shipImage.color = isReady ? _readyColor : _notReadyColor;

        if (_readyButton != null)
        {
            // Only the local player's slot can toggle ready; remote slots show status only
            _readyButton.gameObject.SetActive(isLocalPlayer);
            _readyButton.interactable = isLocalPlayer;
        }

        if (_readyButtonLabel != null)
            _readyButtonLabel.text = isReady ? "Unready" : "Ready";
    }

    #endregion

    #region Private Helpers

    private void HandleReadyButtonClicked()
    {
        OnReadyClicked?.Invoke();
    }

    #endregion
}