using System;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LobbyPanel : NetworkBehaviour
{
    #region Types & Fields

    [Serializable]
    public struct LobbyPlayerData : IEquatable<LobbyPlayerData>
    {
        public int ClientId;
        public bool IsReady;

        public bool Equals(LobbyPlayerData other)
        {
            return ClientId == other.ClientId && IsReady == other.IsReady;
        }
    }

    [Header("Slot Panels (Assign 4)")]
    [SerializeField] private LobbyPlayerPanel[] _playerPanels = new LobbyPlayerPanel[4];

    [Header("Lobby Buttons & Status")]
    [SerializeField] private Button _startGameButton;
    [SerializeField] private TMP_Text _statusText;

    [Header("Rules")]
    [SerializeField] private bool _requireAllReadyToStart = true;

    private readonly SyncList<LobbyPlayerData> _players = new SyncList<LobbyPlayerData>();
    private SessionController _sessionController;

    #endregion


    #region Unity & FishNet Lifecycle

    private void Awake()
    {
        _sessionController = ResolveSessionController();
        _players.OnChange += HandlePlayersChanged;
    }

    private void OnDestroy()
    {
        _players.OnChange -= HandlePlayersChanged;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        _players.Clear();

        foreach (var kvp in ServerManager.Clients)
        {
            if (kvp.Value != null)
                AddPlayerServer(kvp.Value);
        }

        ServerManager.OnRemoteConnectionState += HandleRemoteConnectionState;
        RefreshUi();
    }

    public override void OnStopServer()
    {
        base.OnStopServer();
        ServerManager.OnRemoteConnectionState -= HandleRemoteConnectionState;
        _players.Clear();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        RefreshUi();
    }

    #endregion


    #region UI Button Actions

    public void ToggleLocalReady()
    {
        if (!IsClientInitialized) return;
        ServerToggleReady();
    }

    public void StartGame()
    {
        if (!IsServerInitialized) return;
        ResolveSessionController()?.StartGame();
    }

    public void ReturnToMainMenu()
    {
        ResolveSessionController()?.ReturnToMain();
    }

    #endregion


    #region Server Roster & Ready State

    private void HandleRemoteConnectionState(NetworkConnection conn, RemoteConnectionStateArgs args)
    {
        if (!IsServerInitialized || conn == null) return;

        if (args.ConnectionState == RemoteConnectionState.Started)
            AddPlayerServer(conn);
        else if (args.ConnectionState == RemoteConnectionState.Stopped)
            RemovePlayerServer(conn.ClientId);
    }

    [Server]
    private void AddPlayerServer(NetworkConnection conn)
    {
        if (_players.Count >= _playerPanels.Length) return;

        for (int i = 0; i < _players.Count; i++)
        {
            if (_players[i].ClientId == conn.ClientId)
                return;
        }

        _players.Add(new LobbyPlayerData
        {
            ClientId = conn.ClientId,
            IsReady = false
        });
    }

    [Server]
    private void RemovePlayerServer(int clientId)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            if (_players[i].ClientId == clientId)
            {
                _players.RemoveAt(i);
                return;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void ServerToggleReady(NetworkConnection sender = null)
    {
        if (sender == null) return;

        for (int i = 0; i < _players.Count; i++)
        {
            if (_players[i].ClientId == sender.ClientId)
            {
                LobbyPlayerData updated = _players[i];
                updated.IsReady = !updated.IsReady;
                _players[i] = updated;
                return;
            }
        }
    }

    #endregion


    #region UI Sync & Helpers

    private void HandlePlayersChanged(SyncListOperation op, int index, LobbyPlayerData oldItem, LobbyPlayerData newItem, bool asServer)
    {
        RefreshUi();
    }

    private void RefreshUi()
    {
        int localClientId = ClientManager != null && ClientManager.Connection != null
            ? ClientManager.Connection.ClientId
            : -1;

        bool allReady = _players.Count > 0;

        for (int i = 0; i < _playerPanels.Length; i++)
        {
            LobbyPlayerPanel panel = _playerPanels[i];
            if (panel == null) continue;

            if (i < _players.Count)
            {
                LobbyPlayerData data = _players[i];
                bool isLocal = data.ClientId == localClientId;
                string label = isLocal ? $"Player {i + 1} (You)" : $"Player {i + 1}";
                panel.SetOccupied(label, data.IsReady, isLocal);

                if (!data.IsReady)
                    allReady = false;
            }
            else
            {
                panel.SetEmpty(i);
            }
        }

        bool isHost = IsServerInitialized;

        if (_startGameButton != null)
        {
            _startGameButton.gameObject.SetActive(isHost);
            _startGameButton.interactable = isHost && (!_requireAllReadyToStart || allReady);
        }

        if (_statusText != null)
        {
            if (_players.Count == 0)
                _statusText.text = "Waiting for players...";
            else if (!allReady)
                _statusText.text = "Waiting for all players to ready up...";
            else
                _statusText.text = isHost ? "All players ready! Start when ready." : "All players ready! Waiting for host...";
        }
    }

    private SessionController ResolveSessionController()
    {
        if (_sessionController == null)
            _sessionController = FindFirstObjectByType<SessionController>();

        return _sessionController;
    }

    #endregion
}