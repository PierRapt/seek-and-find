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
        // Sometimes angular velocity is instable.
        rb.angularVelocity = Vector3.zero;

        if (jump)
        {
            // keep current vertical velocity reset to ensure consistent jump impulse
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
        else
        {
            rb.MovePosition(
                rb.position +
                transform.right * move * movementSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(
                rb.rotation *
                Quaternion.Euler(0f, turn * rotationSpeed * Time.fixedDeltaTime, 0f)
            );
        }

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
