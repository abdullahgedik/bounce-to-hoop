using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSwitcher : EditorWindow
{
    private const string SceneFolder = "Assets/_Game/Scenes";
    private const string MenuRoot = "Tools/Bounce to the Hoop/";

    private Vector2 _scroll;

    [MenuItem(MenuRoot + "Level Switcher")]
    private static void Open()
    {
        GetWindow<LevelSwitcher>("Levels");
    }

    [MenuItem(MenuRoot + "Previous Level &PGUP")]
    private static void Previous()
    {
        Step(-1);
    }

    [MenuItem(MenuRoot + "Next Level &PGDN")]
    private static void Next()
    {
        Step(1);
    }

    private void OnGUI()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("< Previous"))
                Previous();

            if (GUILayout.Button("Next >"))
                Next();
        }

        EditorGUILayout.Space();
        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        string current = SceneManager.GetActiveScene().path;

        foreach (string path in GetScenes())
        {
            GUI.backgroundColor = path == current ? Color.green : Color.white;

            if (GUILayout.Button(Path.GetFileNameWithoutExtension(path)))
                Load(path);
        }

        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndScrollView();
    }

    private void OnInspectorUpdate()
    {
        Repaint();
    }

    private static string[] GetScenes()
    {
        return AssetDatabase.FindAssets("t:Scene", new[] { SceneFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .OrderBy(path => path, System.StringComparer.Ordinal)
            .ToArray();
    }

    private static void Step(int direction)
    {
        string[] scenes = GetScenes();
        if (scenes.Length == 0)
            return;

        int index = System.Array.IndexOf(scenes, SceneManager.GetActiveScene().path);
        Load(scenes[(index + direction + scenes.Length) % scenes.Length]);
    }

    private static void Load(string path)
    {
        if (EditorApplication.isPlaying)
        {
            Time.timeScale = 1f;
            EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
        }
        else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            EditorSceneManager.OpenScene(path);
        }
    }
}
