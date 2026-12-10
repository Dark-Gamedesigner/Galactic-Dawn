using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    #region Fields

    [Header("Panels")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _lobbyPanel;
    [SerializeField] private GameObject _gameplayHudPanel;

    [Header("Scene Names")]
    [SerializeField] private string _mainSceneName = "Main";
    [SerializeField] private string _lobbySceneName = "Lobby";
    [SerializeField] private string _gameplaySceneName = "Game";

    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        SceneManager.activeSceneChanged += HandleActiveSceneChanged;
        ApplyScenePanels(SceneManager.GetActiveScene().name);
    }

    private void OnDisable()
    {
        SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
    }

    #endregion

    #region Panel Switching

    private void HandleActiveSceneChanged(Scene previousScene, Scene newScene)
    {
        ApplyScenePanels(newScene.name);
    }

    public void ApplyScenePanels(string sceneName)
    {
        bool isMain = sceneName == _mainSceneName;
        bool isLobby = sceneName == _lobbySceneName;
        bool isGame = sceneName == _gameplaySceneName;

        if (_mainMenuPanel != null) _mainMenuPanel.SetActive(isMain);
        if (_lobbyPanel != null) _lobbyPanel.SetActive(isLobby);
        if (_gameplayHudPanel != null) _gameplayHudPanel.SetActive(isGame);
    }

    #endregion
}