using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelection : MonoBehaviour
{
    public int LevelID;
    [SerializeField] private Image ValidateImage;
    [SerializeField] private GameObject Lock;

    // Update is called once per frame
    void Update()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
            return;
        }
        
        if (ValidateImage == null)
        {
            Debug.LogWarning("Validate image is null !");
        }
        else
        {
            if (GameSceneManager.Instance.GetCurrentLevelID() == LevelID)
                ValidateImage.gameObject.SetActive(true);
            else    
                ValidateImage.gameObject.SetActive(false);
        }

        if (Lock == null)
        {
            Debug.LogWarning("Lock image is null !");
        }
        else
        {
            if (GameSceneManager.Instance.GetLastLevelID() >= LevelID)
                Lock.SetActive(false);
            else    
                Lock.SetActive(true);
        }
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
