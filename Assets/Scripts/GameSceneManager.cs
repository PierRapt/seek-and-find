using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    private GameState gameState;

    private List<string> levels = new List<string>();

    private bool hasNextScene = false;

    public int? currentLevelID;

    // Called at beggining
    // Setup the singleton pattern
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadScenes();
        LoadGameState();

        if (gameState != null) currentLevelID = gameState.lastLevel;
    }

    // Retrieve the scene list from the buld settings
    private void LoadScenes()
    {
        levels.Clear();
        int count = SceneManager.sceneCountInBuildSettings;

        for (int i = 0; i < count; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            levels.Add(System.IO.Path.GetFileNameWithoutExtension(path));
        }
    }

    // Load the game state from memory. If no load found, create a default one.
    private void LoadGameState()
    {
        if (JsonSaveManager.Exists("save.dat"))
        {
            gameState = JsonSaveManager.Load<GameState>("save.dat");
        }
        else
        {
            if (levels.Count == 0)
            {
                Debug.Log("No level entered");
                return;
            }
            gameState = new GameState
            {
                lastLevel = 1
            };
            SaveGameState();
        }
    }

    // Save game state in memory.
    private void SaveGameState()
    {
        if (gameState == null) return;
        JsonSaveManager.Save("save.dat", gameState);
    }

    // Increment the level to the next one.
    public void SetNextScene()
    {
        if (currentLevelID == null) return;

        // If no next scene, keep the current one
        if (currentLevelID >= levels.Count - 1) 
        {
            hasNextScene = false;
            return;
        }
        hasNextScene = true;

        // If we complete the last level, we set to the next one and save
        if (currentLevelID == gameState.lastLevel)
        {
            gameState.lastLevel++;
            SaveGameState();
        }
    }

    public bool IsNextSceneSet()
    {
        return hasNextScene;
    }

    // Return the current level ID.
    public int GetCurrentLevelID()
    {
        return currentLevelID != null ? currentLevelID.Value : -1;
    }

    // Return the last available level ID.
    public int GetLastLevelID()
    {
        return gameState != null ? gameState.lastLevel : -1;
    }

    // Play the next scene
    public void PlayNextScene() 
    {
        if (currentLevelID == null || !IsNextSceneSet()) return;

        LoadScene(currentLevelID.Value + 1);
    }

    // Play the next scene
    public void PlayCurrentScene() 
    {
        if (currentLevelID == null) return;

        LoadScene(currentLevelID.Value);
    }

    // Play the previous scene
    public void PlayPreviousScene() 
    {
        // Play the previous scene only if set
        if (currentLevelID == null || currentLevelID == 0) return;

        LoadScene(currentLevelID.Value - 1);
    }

    // Load a scene
    public void LoadScene(int sceneID)
    {
        currentLevelID = sceneID;

        // Scene 0 is menu, so set to last playable scene
        if (currentLevelID == 0) currentLevelID = gameState.lastLevel;

        string sceneName = levels[sceneID];
        StartCoroutine(LoadYourAsyncScene(sceneName));
    }

    // Load a scene
    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadYourAsyncScene(sceneName));
    }

    // Asyncronously load a scene
    IEnumerator LoadYourAsyncScene(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
