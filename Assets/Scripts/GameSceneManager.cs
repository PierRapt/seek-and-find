using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    public string nextSceneName = "";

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
    }

    public bool IsNextSceneSet()
    {
        return nextSceneName != "";
    }

    // Replay the current scene
    public void ResetCurrentScene()
    {
        LoadScene(SceneManager.GetActiveScene().name);
    }

    // Play the next scene
    public void PlayNextScene() 
    {
        // Play the next scene only if set
        if (!IsNextSceneSet()) return;

        LoadScene(nextSceneName);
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
