using System;
using UnityEngine;
using FishNet.Managing;
using FishNet.Managing.Scened;
using FishNet.Managing.Transporting;
using FishNet.Transporting;

public class SessionController : MonoBehaviour
{
    #region Declaration
    [Header("FishNet")]
    [SerializeField] private NetworkManager _networkManager;

    [Header("Scene Names")]
    [SerializeField] private string _mainScene = "Main";
    [SerializeField] private string _lobbyScene = "Lobby";
    [SerializeField] private string _gameplayScene = "Game";

    public event Action<string> OnStatusChanged;

    private bool _isStartingHost;
    private string _activeScene;
    #endregion


    #region Initialization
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
    private void OnDisable()
    {
        if (_networkManager == null) return;
        _networkManager.ClientManager.OnClientConnectionState -= HandleClientConnectionState;
        _networkManager.ServerManager.OnServerConnectionState -= HandleServerConnectionState;        
    }
    #endregion


    #region Session Handling
    private void HandleServerConnectionState(ServerConnectionStateArgs args)
    {
        throw new NotImplementedException();
    }

    private void HandleClientConnectionState(ClientConnectionStateArgs args)
    {
        throw new NotImplementedException();
    }
    #endregion


    #region Session Actions
    public void HostSession()
    {
        
    }
    public void JoinSession()
    {
        
    }

    public void EnterLobby()
    {
        
    }

    public void StartGame()
    {
        
    }

    #endregion


    #region Scene Maangement
    public void LoadAdditiveScene()
    {
        
    }

    public void UnloadAdditiveScene()
    {
        
    }

    public void ReturnToMain()
    {
        
    }


    private void LoadScene()
    {
        
    }
    private void UnloadScene()
    {
        
    }
    private bool CanServerManageScene()
    {
        return _networkManager != null && _networkManager.IsServerStarted;
    }
    #endregion
}
