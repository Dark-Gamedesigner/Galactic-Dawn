using System;
using UnityEngine;
using FishNet.Managing;
using FishNet.Managing.Scened;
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

    [SerializeField] private bool _autoEnterLobbyOnStart = true;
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
        if (args.ConnectionState == LocalConnectionState.Started && _isStartingHost)
        {
            OnStatusChanged?.Invoke("Host started. Connecting loacl client...");
            _networkManager.ClientManager.StartConnection();
        }
        else if (args.ConnectionState == LocalConnectionState.Stopped)
        {
            _isStartingHost = false;
            OnStatusChanged?.Invoke("Server stopped.");
        }
    }

    private void HandleClientConnectionState(ClientConnectionStateArgs args)
    {
        switch (args.ConnectionState)
        {
            case LocalConnectionState.Starting:
                OnStatusChanged?.Invoke("Connecting...");
                break;
            case LocalConnectionState.Started:
                OnStatusChanged?.Invoke("Connected.");
                if (CanServerManageScene())
                {
                    if (_autoEnterLobbyOnStart && !string.IsNullOrWhiteSpace(_lobbyScene))
                        EnterLobby();
                    else if (!string.IsNullOrWhiteSpace(_gameplayScene))
                        StartGame();
                }
                break;
            
            case LocalConnectionState.Stopped:
                _isStartingHost = false;
                OnStatusChanged?.Invoke("Disconnnected.");
                break;
        }
    }
    #endregion


    #region Session Actions
    public void HostSession()
    {
        if (_networkManager == null) return;
        _isStartingHost = true;
        OnStatusChanged?.Invoke("Starting host...");
        _networkManager.ServerManager.StartConnection();
    }
    public void JoinSession(string adress)
    {
        if (_networkManager == null) return;
        _isStartingHost = false;

        string targetAdress = string.IsNullOrWhiteSpace(adress) ? "127.0.0.1" : adress.Trim();
        _networkManager.TransportManager.Transport.SetClientAddress(targetAdress);

        OnStatusChanged?.Invoke($"Connecting to {targetAdress}...");
        _networkManager.ClientManager.StartConnection();
    }

    public void EnterLobby()
    {
        if (!CanServerManageScene() || string.IsNullOrWhiteSpace(_lobbyScene)) return;
        LoadScene(_lobbyScene, additive: false);
        _activeScene = _lobbyScene;
    }

    public void StartGame()
    {
        if (!CanServerManageScene() || string.IsNullOrWhiteSpace(_gameplayScene)) return;
        if (!string.IsNullOrEmpty(_activeScene) && _activeScene != _gameplayScene)
            UnloadScene(_activeScene);
        LoadScene(_gameplayScene, additive: false);
        _activeScene = _gameplayScene;
    }

    #endregion


    #region Scene Management
    public void LoadAdditiveScene(string sceneName)
    {
        if (!CanServerManageScene() || string.IsNullOrWhiteSpace(sceneName)) return;
        LoadScene(sceneName, additive: true);
    }

    public void UnloadAdditiveScene(string sceneName)
    {
        if (!CanServerManageScene() || string.IsNullOrWhiteSpace(sceneName)) return;
        UnloadScene(sceneName);
    }

    public void ReturnToMain()
    {
        if (_networkManager == null) return;
        if (_networkManager.ServerManager.Started)
            _networkManager.ServerManager.StopConnection(true);
        if (_networkManager.ClientManager.Started)
            _networkManager.ClientManager.StopConnection();
        
        _isStartingHost = false;
        _activeScene = null;

        if (!string.IsNullOrWhiteSpace(_mainScene))
            UnityEngine.SceneManagement.SceneManager.LoadScene(_mainScene);
    }


    private void LoadScene(string sceneName, bool additive)
    {
        if (_networkManager == null || string.IsNullOrWhiteSpace(sceneName)) return;
        SceneLoadData sld = new(sceneName)
        {
            ReplaceScenes = additive ? ReplaceOption.None : ReplaceOption.All
        };

        _networkManager.SceneManager.LoadGlobalScenes(sld);
    }
    private void UnloadScene(string sceneName)
    {
        if (_networkManager == null || string.IsNullOrWhiteSpace(sceneName)) return;
        SceneUnloadData sud = new(sceneName);
        _networkManager.SceneManager.UnloadGlobalScenes(sud);
    }
    private bool CanServerManageScene()
    {
        return _networkManager != null && _networkManager.IsServerStarted;
    }
    #endregion
}
