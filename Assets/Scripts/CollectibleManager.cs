using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    private int nbCollectibleTotal; // Total number of collectible existing
    private int nbCollectibleAcquired; // Total number of collectible acquired by the player

    public TextMeshProUGUI  text; // The displayed text
    [SerializeField] private GameObject LevelCompletedWindow;

    // Start is called before the first frame update
    void Start()
    {
        LevelCompletedWindow.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        text.text = $"Collectible: {nbCollectibleAcquired}/{nbCollectibleTotal}";

        // Level completed
        if (nbCollectibleAcquired == nbCollectibleTotal)
        {
            if (GameSceneManager.Instance != null)
                GameSceneManager.Instance.SetNextScene();
            LevelCompletedWindow.SetActive(true);

            // Set Time.timeScale to 0 to pause gameplay
            Time.timeScale = 0;
        }
        else Time.timeScale = 1;
    }

    // Register an existing collectibled
    public void AddCollectible() 
    {
        nbCollectibleTotal++;
    }

    // Register an acquired collectible
    public void AcquireCollectible() 
    {
        nbCollectibleAcquired++;
    }

    // Get the number of collectedCollectible
    public int GetNbCollectibleAcquired() {return nbCollectibleAcquired;}
}
