using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Replay the current scene
    public void ResetCurrentScene()
    {
        if (GameSceneManager.Instance == null) return;

        GameSceneManager.Instance.ResetCurrentScene();
    }

    // Play the next scene
    public void PlayNextScene() 
    {
        if (GameSceneManager.Instance == null) return;

        GameSceneManager.Instance.PlayNextScene();
    }

    // Play the previous scene
    public void PlayPreviousScene() 
    {
        if (GameSceneManager.Instance == null) return;

        GameSceneManager.Instance.PlayPreviousScene();
    }

    // Load a scene
    public void LoadScene(int sceneID)
    {
        if (GameSceneManager.Instance == null) return;

        GameSceneManager.Instance.LoadScene(sceneID);
    }

    // Exit the game
    public void ExitGame()
    {
        Application.Quit();
    }
}
