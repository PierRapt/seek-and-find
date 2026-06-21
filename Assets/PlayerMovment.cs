using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovment : MonoBehaviour
{
    public float movementSpeed = 1; // Use custom speed to adapt the player movements.
    public float rotationSpeed = 1; // Use custom speed to adapt the player rotation.
    public float jumpForce = 1; // Use custom speed to adapt the player jump.

    private Rigidbody rb;
    private bool isJumpButtonPressed = false;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Fix X and Z rotations to avoid player falling
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                 RigidbodyConstraints.FreezeRotationZ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        float move = 0f;
        float turn = 0f;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.Z))
            move = 1f;

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            move = -1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            turn = 1f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Q))
            turn = -1f;
        
        if (Input.GetKey(KeyCode.Space) && PlayerState.Instance != null && !PlayerState.Instance.isJumping && !isJumpButtonPressed)
        {
            isJumpButtonPressed = true;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }  

        if(!Input.GetKey(KeyCode.Space) && isJumpButtonPressed)
            isJumpButtonPressed = false;

        rb.MovePosition(
            rb.position +
            transform.right * move * movementSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(0f, turn * rotationSpeed * Time.fixedDeltaTime, 0f)
        );
    }
}
