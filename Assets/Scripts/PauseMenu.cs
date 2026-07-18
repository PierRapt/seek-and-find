using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public bool isPaused; // Flag to track pause state
    public string HomeSceneName;
    [SerializeField] private GameObject pauseMenu; // Hold the actual Menu object (panel)

    private void Awake() {
        ResumeGame();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Toggle pause state on Escape key press
            isPaused = !isPaused;
            if (isPaused)
            {
                PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        // Set Time.timeScale to 0 to pause gameplay
        Time.timeScale = 0;
        // Make PauseMenu panel visible (activate its gameObject)
        pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        // Set Time.timeScale back to 1 to resume gameplay
        Time.timeScale = 1;
        // Hide PauseMenu panel (deactivate its gameObject)
        pauseMenu.SetActive(false);
    }

    public void ReturnHome()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
        }
        else {
            GameSceneManager.Instance.LoadScene(HomeSceneName);
        }
    }
}
