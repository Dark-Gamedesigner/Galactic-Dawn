using System;
using UnityEngine;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Managing.Transporting;
using FishNet.Transporting;

public class SessionController : MonoBehaviour
{
    [Header("FishNet")]
    [SerializeField] private NetworkManager _networkManager;

    [Header("Scene Names")]
    [SerializeField] private string _mainScene = "Main";
    [SerializeField] private string _lobbyScene = "Lobby";
    [SerializeField] private string _gameplayScene = "Game";

    public event Action<string> OnStatusChanged;

    private bool _isStartingHost;
    private string _activeScene;

    private void Awake()
    {
        if (_networkManager == null) FindFirstObjectByType<NetworkManager>();
    }
    private void OnEnable()
    {
        if (_networkManager == null) return;
        _networkManager.ClientManager.OnClientConnectionState += HandleClientConnectionState;
        _networkManager.ServerManager.OnServerConnectionState += HandleServerConnectionState;
    }

    private void HandleServerConnectionState(ServerConnectionStateArgs args)
    {
        throw new NotImplementedException();
    }

    private void HandleClientConnectionState(ClientConnectionStateArgs args)
    {
        throw new NotImplementedException();
    }
}
