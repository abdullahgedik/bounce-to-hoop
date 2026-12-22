using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIPanel _panel;
    [Tooltip("Starts the first level.")]
    [SerializeField] private Button _playButton;
    [Tooltip("Optional. Loads the main menu.")]
    [SerializeField] private Button _mainMenuButton;
    [SerializeField] private Button _quitButton;
    [Tooltip("Found in the scene if empty.")]
    [SerializeField] private MainMenu _mainMenu;

    private void Awake()
    {
        if (_mainMenu == null)
            _mainMenu = FindAnyObjectByType<MainMenu>();

        if (_mainMenu == null)
            _mainMenu = gameObject.AddComponent<MainMenu>();
    }

    private void OnEnable()
    {
        if (_playButton != null)
            _playButton.onClick.AddListener(OnPlay);

        if (_mainMenuButton != null)
            _mainMenuButton.onClick.AddListener(OnMainMenu);

        if (_quitButton != null)
            _quitButton.onClick.AddListener(OnQuit);

        if (_panel != null)
        {
            _panel.Hide(true);
            _panel.Show();
        }
    }

    private void OnDisable()
    {
        if (_playButton != null)
            _playButton.onClick.RemoveListener(OnPlay);

        if (_mainMenuButton != null)
            _mainMenuButton.onClick.RemoveListener(OnMainMenu);

        if (_quitButton != null)
            _quitButton.onClick.RemoveListener(OnQuit);
    }

    private void OnPlay()
    {
        _mainMenu.StartGame();
    }

    private void OnMainMenu()
    {
        _mainMenu.LoadMainMenu();
    }

    private void OnQuit()
    {
        _mainMenu.ExitGame();
    }
}
