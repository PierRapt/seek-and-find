using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    private int nbCollectibleTotal; // Total number of collectible existing
    private int nbCollectibleAcquired; // Total number of collectible acquired by the player

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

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
}
