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
            jump = true;
        }
    }

    void FixedUpdate()
    {
        // No instable x and z velocity, only along y. We want to keep the y velocity for jumps, 
        // but no higher than the jump force 
        if (rb.velocity.y > jumpForce)
            rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.MovePosition(
            rb.position +
            transform.right * move * movementSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(
            rb.rotation *
            Quaternion.Euler(0f, turn * rotationSpeed * Time.fixedDeltaTime, 0f)
        );

        if (jump)
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

        PlaySounds();

        move = 0f;
        turn = 0f;
        jump = false;
    }

    // Play the sounds for walking and jumping
    private void PlaySounds()
    {
        if (PlayerUI.Instance == null) return;

        // Walk sound
        if (!jump && (move != 0f || turn != 0f))
            PlayerUI.Instance.Walk();
        else
            PlayerUI.Instance.StopWalk();

        // Jump sound
        if (jump)
        {
            PlayerUI.Instance.Jump();
        }
    }
}
