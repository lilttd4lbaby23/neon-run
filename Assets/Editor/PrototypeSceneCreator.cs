using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeSceneCreator
{
    private const string ScenePath = "Assets/Scenes/NeonRunPrototype.unity";

    [MenuItem("Neon Run/Create Prototype Scene")]
    public static void CreatePrototypeScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);
        GameObject bootstrap = new GameObject("Neon Run Prototype");
        bootstrap.AddComponent<PrototypeBootstrap>();

        Directory.CreateDirectory("Assets/Scenes");
        if (!EditorSceneManager.SaveScene(scene, ScenePath))
        {
            Debug.LogError($"Could not save the prototype scene at {ScenePath}.");
            return;
        }

        List<EditorBuildSettingsScene> buildScenes =
            new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool alreadyIncluded = buildScenes.Exists(
            buildScene => buildScene.path == ScenePath);
        if (!alreadyIncluded)
        {
            buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }
    }
}
