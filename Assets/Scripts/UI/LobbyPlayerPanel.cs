using System;
using UnityEngine;
using UnityEngine.UI;
using FishNet.Object;
using TMPro;

public class LobbyPlayerPanel : NetworkBehaviour
{
     [Header("References")]
     [SerializeField] private TMP_Text _playerNameText;
     [SerializeField] private TMP_Text _stateText;
     [SerializeField] private Image _shipImage;
     [SerializeField] private Button _readyButton;

     [Header("State Colors")]
     [SerializeField] private Color _emptyColor = new();
     [SerializeField] private Color _notReadyColor = new();
     [SerializeField] private Color _readyColor = new();

     public event Action OnReadyClicked;

     public void SetEmpty(int slotIndex)
     {
          if (_playerNameText != null)
               _playerNameText.text = $"Player {slotIndex +1 }";
          if (_stateText != null)
          {
               _stateText.text = "Waiting...";
               _stateText.color = _emptyColor;
          }

          if (_shipImage != null)
          {
               _shipImage.color = _emptyColor;
          }

          if (_readyButton != null)
               _readyButton.interactable = false;
     }
     public void SetOccupied(string playerName, bool isReady, bool isLocalPlayer)
     {
          if (_playerNameText != null)
               _playerNameText.text = playerName;
          if (_stateText != null)
          {
               _stateText.text = isReady ? "Ready" : "Not Ready";
               _stateText.color = isReady ? _readyColor : _notReadyColor;
          }

          if (_shipImage != null)
               _shipImage.color = Color.white;
          if (_readyButton != null)
               _readyButton.interactable = isLocalPlayer;
     }

}