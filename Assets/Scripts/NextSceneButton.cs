using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextSceneButton : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogWarning("GameSceneManager instance is null !");
            gameObject.SetActive(false);
        }
        else if (!GameSceneManager.Instance.IsNextSceneSet()) {
            Debug.LogWarning("No next scene set in GameSceneManager");
            gameObject.SetActive(false);
        }
        else gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
