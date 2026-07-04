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

        if (PlayerState.Instance != null)
        {
            PlayerState.Instance.isJumping = false;
        }
    }

    void OnTriggerExit(Collider other)
    {
        foreach (GameObject obj in IgnoreColliders)
        {
            if (other == obj)
                return;
        }

        if (PlayerState.Instance != null)
        {
            PlayerState.Instance.isJumping = true;
        }
    }
}
