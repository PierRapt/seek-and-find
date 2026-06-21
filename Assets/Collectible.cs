using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    public GameObject player;
    public CollectibleManager CollectibleManager;

    public bool isCollectible = true;

    // Start is called before the first frame update
    void Start()
    {
        if (isCollectible)
            CollectibleManager?.AddCollectible();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // If the player touch the collectible, call the callback
    private void OnTriggerEnter(Collider other)
    {
        if(isCollectible && other.gameObject.name == player.gameObject.name)
        {
            CollectibleManager?.AcquireCollectible();
            this.gameObject.SetActive(false);
        }
    }
}
