using System;
using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using FishNet.Transporting;

public class LobbyNetwork : NetworkBehaviour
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

    public const int MaxPlayers = 4;

    public event Action OnLobbyChanged;

    private readonly SyncList<LobbyPlayerData> _players = new SyncList<LobbyPlayerData>();

    public IReadOnlyList<LobbyPlayerData> Players => _players;
    public new bool IsHost => IsServerInitialized;

    public int LocalClientId =>
        ClientManager != null && ClientManager.Connection != null
            ? ClientManager.Connection.ClientId
            : -1;

    #endregion

    #region Unity & FishNet Lifecycle

    private void Awake()
    {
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
        OnLobbyChanged?.Invoke();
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
        OnLobbyChanged?.Invoke();
    }

    #endregion

    #region Public Lobby Actions

    public void RequestToggleReady()
    {
        if (!IsClientInitialized) return;
        ServerToggleReady();
    }

    public bool AreAllPlayersReady()
    {
        if (_players.Count == 0) return false;

        for (int i = 0; i < _players.Count; i++)
        {
            if (!_players[i].IsReady)
                return false;
        }

        return true;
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
        if (_players.Count >= MaxPlayers) return;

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

    #region Sync Callbacks

    private void HandlePlayersChanged(SyncListOperation op, int index, LobbyPlayerData oldItem, LobbyPlayerData newItem, bool asServer)
    {
        OnLobbyChanged?.Invoke();
    }

    #endregion
}