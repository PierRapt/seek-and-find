using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovment : MonoBehaviour
{
    public float movementSpeed = 1; // Use custom speed to adapt the player movements.
    public float rotationSpeed = 1; // Use custom speed to adapt the player rotation.
    public float jumpForce = 1; // Use custom speed to adapt the player jump.

    private Rigidbody rb;

    private float move = 0f;
    private float turn = 0f;
    private bool jump = false;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        move = 0f;
        turn = 0f;
        jump = false;

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.Z))
            move = 1f;

        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            move = -1f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            turn = 1f;

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.Q))
            turn = -1f;
        
        if (Input.GetKeyDown(KeyCode.Space) && PlayerState.Instance != null && !PlayerState.Instance.isJumping)
        {            
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jump = true;
        }
        rb.MovePosition(
            rb.position +
            transform.right * move * movementSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(0f, turn * rotationSpeed * Time.fixedDeltaTime, 0f)
        );

        PlaySounds();
    }

    // Play the sounds for walking and jumping
    private void PlaySounds()
    {
        if (PlayerSoundManager.Instance == null) return;

        // Walk sound
        if (!jump && (move != 0f || turn != 0f))
            PlayerSoundManager.Instance.Walk();
        else
            PlayerSoundManager.Instance.StopWalk();

        // Jump sound
        if (jump)
        {
            PlayerSoundManager.Instance.Jump();
        }
    }
}
