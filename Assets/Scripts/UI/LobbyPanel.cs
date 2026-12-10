using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPanel : MonoBehaviour
{
    #region Fields

    [Header("Slot Panels (Assign 4)")]
    [SerializeField] private LobbyPlayerPanel[] _playerPanels = new LobbyPlayerPanel[4];

    [Header("Lobby Buttons & Status")]
    [SerializeField] private Button _startGameButton;
    [SerializeField] private Button _leaveLobbyButton;
    [SerializeField] private TMP_Text _statusText;

    [Header("Rules")]
    [SerializeField] private bool _requireAllReadyToStart = true;

    private LobbyNetwork _lobbyNetwork;
    private SessionController _sessionController;
    private bool _isSubscribed;

    #endregion

    #region Unity Lifecycle

    private void OnEnable()
    {
        EnsureLobbyNetworkHooked();
        ResolveSessionController();
        RefreshUi();
    }

    private void OnDisable()
    {
        UnhookLobbyNetwork();
    }

    #endregion

    #region UI Button Actions

    public void ToggleLocalReady()
    {
        EnsureLobbyNetworkHooked()?.RequestToggleReady();
    }

    public void StartGame()
    {
        LobbyNetwork lobby = EnsureLobbyNetworkHooked();
        if (lobby == null || !lobby.IsHost) return;

        ResolveSessionController()?.StartGame();
    }

    public void LeaveLobby()
    {
        ResolveSessionController()?.ReturnToMain();
    }

    #endregion

    #region Dependency Resolution & UI Sync

    private LobbyNetwork EnsureLobbyNetworkHooked()
    {
        if (_lobbyNetwork == null)
            _lobbyNetwork = FindFirstObjectByType<LobbyNetwork>();

        if (_lobbyNetwork != null && !_isSubscribed)
        {
            _lobbyNetwork.OnLobbyChanged += RefreshUi;
            _isSubscribed = true;
        }

        return _lobbyNetwork;
    }

    private void UnhookLobbyNetwork()
    {
        if (_lobbyNetwork != null && _isSubscribed)
            _lobbyNetwork.OnLobbyChanged -= RefreshUi;

        _isSubscribed = false;
    }

    private SessionController ResolveSessionController()
    {
        if (_sessionController == null)
            _sessionController = FindFirstObjectByType<SessionController>();

        return _sessionController;
    }

    private void RefreshUi()
    {
        LobbyNetwork lobby = EnsureLobbyNetworkHooked();
        int playerCount = lobby != null ? lobby.Players.Count : 0;
        int localClientId = lobby != null ? lobby.LocalClientId : -1;
        bool allReady = lobby != null && lobby.AreAllPlayersReady();
        bool isHost = lobby != null && lobby.IsHost;

        for (int i = 0; i < _playerPanels.Length; i++)
        {
            LobbyPlayerPanel panel = _playerPanels[i];
            if (panel == null) continue;

            if (i < playerCount)
            {
                LobbyNetwork.LobbyPlayerData data = lobby.Players[i];
                bool isLocal = data.ClientId == localClientId;
                string label = isLocal ? $"Player {i + 1} (You)" : $"Player {i + 1}";
                panel.SetOccupied(label, data.IsReady, isLocal);
            }
            else
            {
                panel.SetEmpty(i);
            }
        }

        if (_startGameButton != null)
        {
            _startGameButton.gameObject.SetActive(isHost);
            _startGameButton.interactable = isHost && (!_requireAllReadyToStart || allReady);
        }

        if (_leaveLobbyButton != null)
            _leaveLobbyButton.interactable = true;

        if (_statusText != null)
        {
            if (playerCount == 0)
                _statusText.text = "Waiting for players...";
            else if (!allReady)
                _statusText.text = "Waiting for all players to ready up...";
            else
                _statusText.text = isHost
                    ? "All players ready! Start when ready."
                    : "All players ready! Waiting for host...";
        }
    }

    #endregion
}