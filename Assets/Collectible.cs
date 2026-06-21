using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    public GameObject player;
    public CollectibleManager CollectibleManager;

    // Start is called before the first frame update
    void Start()
    {
        CollectibleManager?.AddCollectible();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // If the player touch the collectible, call the callback
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == player.gameObject.name)
        {
            CollectibleManager?.AcquireCollectible();
            this.gameObject.SetActive(false);
        }
    }
}
