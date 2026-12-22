using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MainMenu : MonoBehaviour
{
    private const int MainMenuIndex = 0;
    private const int FirstLevelIndex = 1;

    private bool _loading;

    public void StartGame()
    {
        Load(FirstLevelIndex);
    }

    public void LoadMainMenu()
    {
        Load(MainMenuIndex);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void Load(int buildIndex)
    {
        if (_loading)
            return;

        if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("MainMenu: build index " + buildIndex + " is not in the build settings.");
            return;
        }

        _loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(buildIndex);
    }
}
