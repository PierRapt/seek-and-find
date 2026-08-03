using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TutoManager : MonoBehaviour
{
    // The collectible manager that hold the number of collected collectibles
    [SerializeField] private CollectibleManager collectibleManager; 

    // The displayed text
    [SerializeField] private TextMeshProUGUI text; 
    [SerializeField] private GameObject textBG;

    // Hold the text to display after collecting a certain number of collectibles
    [SerializeField] private List<TutoText> tutoTexts; 

    // Start is called before the first frame update
    void Start()
    {
        text.text = "";
        if (collectibleManager == null)
            Debug.LogError("No collectible manager registred in tuto manager");
        if (text == null)
            Debug.LogError("No text field registred in tuto manager");
        if (tutoTexts == null)
            tutoTexts = new List<TutoText>();

        if (textBG != null)
            textBG.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (collectibleManager == null || text == null) return;

        // The number of collected collectibles
        int nbCollectibleCollected = collectibleManager.GetNbCollectibleAcquired();
        // The higher member of the list handled. We whant the display text to have the value 
        // of the higest possible text member in the list.
        int higherMinHandled = 0;
        foreach (TutoText tutoText in tutoTexts)
        {
            // If we collect enought collectibles, and is higher than the highest handled member (or equals)
            if (nbCollectibleCollected >= tutoText.minCollectibleAcquired && tutoText.minCollectibleAcquired >= higherMinHandled)
            {
                text.text = tutoText.text;
                higherMinHandled = tutoText.minCollectibleAcquired;

                // Display or not the text background
                if (textBG != null)
                {
                    if (text.text == "")
                        textBG.SetActive(false);
                    else    
                        textBG.SetActive(true);
                }
            }
                
        }
    }

    [Serializable]
    public class TutoText
    {
        public int minCollectibleAcquired;
        public string text;
    }
}
