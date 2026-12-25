using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static event Action<bool> OnPauseToggle;
    public static event Action OnGameOver;
    public static event Action OnLevelWon;

    [Header("Debug & Test")]
    [SerializeField] private bool _isTestLevel = false;

    private bool _isGamePaused = false;
    private bool _ballIsDead = false;
    private bool _isLevelWon = false;
    private bool _isLoadingScene = false;
    private InputAction _pauseAction;
    private InputAction _retryAction;

    void Awake()
    {
        _pauseAction = InputSystem.actions.FindAction("Gameplay/Pause");
        _retryAction = InputSystem.actions.FindAction("Gameplay/Retry");
    }

    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        BallHealth.OnBallDeath += PlayerIsDead;
        Hoop.OnHoopScored += LevelWon;
    }

    private void OnDisable()
    {
        BallHealth.OnBallDeath -= PlayerIsDead;
        Hoop.OnHoopScored -= LevelWon;
    }

    private void Update()
    {
        if (_pauseAction.WasPressedThisFrame())
        {
            PauseGame();
        }

        if (_retryAction.WasPressedThisFrame())
        {
            Retry();
        }
    }

    public bool IsTestLevel => _isTestLevel || SceneManager.GetActiveScene().buildIndex < 0;

    public void PlayerIsDead()
    {
        GameOver();
    }

    private void ResetPause()
    {
        if (!_isGamePaused)
            return;

        _isGamePaused = false;
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (_ballIsDead || _isLevelWon || _isLoadingScene)
            return;

        _isGamePaused = !_isGamePaused;
        Time.timeScale = _isGamePaused ? 0f : 1f;

        OnPauseToggle?.Invoke(_isGamePaused);
    }

    public void GameOver()
    {
        if (_ballIsDead || _isLevelWon || _isLoadingScene)
            return;

        _ballIsDead = true;
        ResetPause();

        OnGameOver?.Invoke();
    }

    public void Retry()
    {
        ReloadCurrentScene();
    }

    public void NextScene()
    {
        if (_isLoadingScene)
            return;

        if (IsTestLevel)
        {
            ReloadCurrentScene();
            return;
        }

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0;

        LoadScene(nextIndex);
    }

    private void LoadScene(int buildIndex)
    {
        _isLoadingScene = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }

    private void ReloadCurrentScene()
    {
        if (_isLoadingScene)
            return;

        _isLoadingScene = true;
        Time.timeScale = 1f;

        Scene scene = SceneManager.GetActiveScene();

#if UNITY_EDITOR
        if (scene.buildIndex < 0)
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif

        SceneManager.LoadScene(scene.buildIndex);
    }

    public void LoadMainMenu()
    {
        if (_isLoadingScene)
            return;

        LoadScene(0);
    }

    public void LevelWon()
    {
        if (_isLevelWon || _ballIsDead || _isLoadingScene)
            return;

        _isLevelWon = true;
        ResetPause();

        OnLevelWon?.Invoke();
    }
}
