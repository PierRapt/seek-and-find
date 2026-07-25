using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    public int LevelID;
    [SerializeField] private Image ValidateImage;

    // Update is called once per frame
    void Update()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
            return;
        }
        
        if (GameSceneManager.Instance.GetCurrentLevelID() == LevelID)
            ValidateImage.gameObject.SetActive(true);
        else    
            ValidateImage.gameObject.SetActive(false);
    }

    public void OnClicked()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
            return;
        }

        GameSceneManager.Instance.currentLevelID = LevelID;
    }
}
