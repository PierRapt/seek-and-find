using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Collectible : MonoBehaviour
{
    public GameObject player;
    public CollectibleManager CollectibleManager;
    [SerializeField] private GameObject collectibleVisual;

    // Variables for sound
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip collect;
    private bool isCollecting = false;

    // Start is called before the first frame update
    void Start()
    {
        CollectibleManager?.AddCollectible();

        if (player == null)
            Debug.LogError("No player instance for collectible");

        if (CollectibleManager == null)
            Debug.LogError("No CollectibleManager instance for collectible");

        if (audioSource == null)
            Debug.LogError("No audioSource instance for collectible");

        if (collect == null)
            Debug.LogError("No collect sound instance for collectible");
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
            PlayCollectSound();
            collectibleVisual.SetActive(false);
            GetComponent<Collider>().enabled = false;
        }
    }

    // Plat the collect sound
    private void PlayCollectSound()
    {
        if (audioSource == null || collect == null) return;

        // If a sound for collecting is already playing, return
        if (audioSource.isPlaying && isCollecting) return;

        isCollecting = true;
        audioSource.clip = collect;
        audioSource.Play();
    }
}
