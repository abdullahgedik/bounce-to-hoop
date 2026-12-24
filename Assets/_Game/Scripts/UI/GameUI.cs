using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Optional. Found in the scene if empty.")]
    [SerializeField] private GameManager _gameManager;

    [Header("HUD")]
    [SerializeField] private UIPanel _hudPanel;
    [SerializeField] private TMP_Text _levelNumberText;
    [SerializeField] private Button _pauseButton;

    [Header("Pause")]
    [SerializeField] private UIPanel _pausePanel;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _pauseRetryButton;
    [SerializeField] private Button _pauseMainMenuButton;

    [Header("Game Over")]
    [SerializeField] private UIPanel _gameOverPanel;
    [SerializeField] private Button _tryAgainButton;
    [SerializeField] private Button _gameOverMainMenuButton;

    [Header("Level Complete")]
    [SerializeField] private UIPanel _levelCompletePanel;
    [SerializeField] private TMP_Text _levelCompleteTitleText;
    [SerializeField] private Button _nextLevelButton;
    [SerializeField] private Button _levelCompleteRetryButton;
    [SerializeField] private Button _levelCompleteMainMenuButton;

    [Header("Timing")]
    [Tooltip("Time to see the death effect before the panel covers it.")]
    [SerializeField] private float _gameOverDelay = 0.6f;
    [SerializeField] private float _levelCompleteDelay = 0.5f;

    private bool _isLoading;

    private void Awake()
    {
        if (_gameManager == null)
            _gameManager = FindAnyObjectByType<GameManager>();

        if (_gameManager == null)
            Debug.LogWarning("GameUI: no GameManager found in the scene.", this);

        if (_pausePanel != null) _pausePanel.Hide(true);
        if (_gameOverPanel != null) _gameOverPanel.Hide(true);
        if (_levelCompletePanel != null) _levelCompletePanel.Hide(true);
        if (_hudPanel != null) _hudPanel.Show(true);

        if (_levelNumberText != null)
            _levelNumberText.text = IsTestLevel ? "T" : GetLevel().ToString();

        AddListener(_pauseButton, OnPauseClicked);
        AddListener(_resumeButton, OnPauseClicked);
        AddListener(_pauseRetryButton, OnRetryClicked);
        AddListener(_pauseMainMenuButton, OnMainMenuClicked);
        AddListener(_tryAgainButton, OnRetryClicked);
        AddListener(_gameOverMainMenuButton, OnMainMenuClicked);
        AddListener(_nextLevelButton, OnNextLevelClicked);
        AddListener(_levelCompleteRetryButton, OnRetryClicked);
        AddListener(_levelCompleteMainMenuButton, OnMainMenuClicked);
    }

    private bool IsTestLevel => _gameManager != null ? _gameManager.IsTestLevel : GetLevel() < 0;

    private static int GetLevel()
    {
        return SceneManager.GetActiveScene().buildIndex;
    }

    private void OnEnable()
    {
        GameManager.OnPauseToggle += HandlePauseToggle;
        GameManager.OnGameOver += HandleGameOver;
        GameManager.OnLevelWon += HandleLevelWon;
    }

    private void OnDisable()
    {
        GameManager.OnPauseToggle -= HandlePauseToggle;
        GameManager.OnGameOver -= HandleGameOver;
        GameManager.OnLevelWon -= HandleLevelWon;
    }

    private static void AddListener(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null)
            button.onClick.AddListener(action);
    }

    private void HandlePauseToggle(bool isPaused)
    {
        if (isPaused)
        {
            if (_hudPanel != null) _hudPanel.Hide();
            if (_pausePanel != null) _pausePanel.Show();
        }
        else
        {
            if (_pausePanel != null) _pausePanel.Hide();
            if (_hudPanel != null) _hudPanel.Show();
        }
    }

    private void HandleGameOver()
    {
        if (_hudPanel != null) _hudPanel.Hide();
        if (_pausePanel != null) _pausePanel.Hide(true);
        ShowDelayed(_gameOverPanel, _gameOverDelay);
    }

    private void HandleLevelWon()
    {
        if (_levelCompleteTitleText != null)
            _levelCompleteTitleText.text = IsTestLevel ? "LEVEL COMPLETE!" : "LEVEL " + GetLevel() + " COMPLETE!";

        if (_hudPanel != null) _hudPanel.Hide();
        if (_pausePanel != null) _pausePanel.Hide(true);
        ShowDelayed(_levelCompletePanel, _levelCompleteDelay);
    }

    private void ShowDelayed(UIPanel panel, float delay)
    {
        if (panel != null)
            DOVirtual.DelayedCall(delay, () => panel.Show()).SetLink(gameObject);
    }

    private void OnPauseClicked()
    {
        if (_isLoading || _gameManager == null)
            return;

        _gameManager.PauseGame();
    }

    private void OnRetryClicked()
    {
        if (_isLoading || _gameManager == null)
            return;

        _isLoading = true;
        _gameManager.Retry();
    }

    private void OnNextLevelClicked()
    {
        if (_isLoading || _gameManager == null)
            return;

        _isLoading = true;
        _gameManager.NextScene();
    }

    private void OnMainMenuClicked()
    {
        if (_isLoading || _gameManager == null)
            return;

        _isLoading = true;
        _gameManager.LoadMainMenu();
    }
}
