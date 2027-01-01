using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class WebStartScene
{
    public const string Path = "Assets/Scenes/WebStart.unity";

    [MenuItem("OneUp/Localization/Create Web Start Scene")]
    public static void Create()
    {
        if (File.Exists(Path))
        {
            Debug.Log($"OneUp Localization: {Path} already exists");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        bool isUntitledOpen = string.IsNullOrEmpty(SceneManager.GetActiveScene().path);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, isUntitledOpen ? NewSceneMode.Single : NewSceneMode.Additive);
        SceneManager.MoveGameObjectToScene(new GameObject(nameof(WebStart), typeof(WebStart)), scene);
        EditorSceneManager.SaveScene(scene, Path);
        if (!isUntitledOpen)
            EditorSceneManager.CloseScene(scene, true);
        Debug.Log($"OneUp Localization: created {Path}");
    }
}
