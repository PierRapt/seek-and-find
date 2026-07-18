using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public string nextSceneToPlay = "";

    // Start is called before the first frame update
    void Start()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
        }
        else {
            GameSceneManager.Instance.nextSceneName = nextSceneToPlay;
        }
    }

    // Exit the game
    public void ExitGame()
    {
        Application.Quit();
    }
}
