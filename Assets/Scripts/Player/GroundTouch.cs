using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundTouch : MonoBehaviour
{
    public GameObject[] IgnoreColliders;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay(Collider other)
    {
        foreach (GameObject obj in IgnoreColliders)
        {
            if (other == obj)
                return;
        }

        if (PlayerState.Instance != null && PlayerState.Instance.isJumping == true)
        {
            PlayerState.Instance.isJumping = false;
            PlayGroundTouchSound();
        }
    }

    void OnTriggerExit(Collider other)
    {
        foreach (GameObject obj in IgnoreColliders)
        {
            if (other == obj)
                return;
        }

        if (PlayerState.Instance != null && PlayerState.Instance.isJumping == false)
        {
            PlayerState.Instance.isJumping = true;
        }
    }

    // Play the sound when the player is touching the ground
    private void PlayGroundTouchSound()
    {
        if (PlayerSoundManager.Instance == null) return;

        PlayerSoundManager.Instance.Fall();
    }
}
