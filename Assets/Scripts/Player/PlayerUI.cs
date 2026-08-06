using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public static PlayerUI Instance { get; private set; }

    [SerializeField] private Animator playerAnimator;

    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip walk;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip fall;

    private bool isWalking = false;
    private bool isJumping = false;
    private bool isFalling = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (audioSource == null)
            Debug.LogError("No audioSource instance for player");

        if (walk == null)
            Debug.LogError("No walk sound instance for player");

        if (jump == null)
            Debug.LogError("No jump sound instance for player");

        if (fall == null)
            Debug.LogError("No fall sound instance for player");

        if (playerAnimator == null)
            Debug.LogError("No playerAnimator instance for player");
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // Play the walk sound and animation
    public void Walk()
    {
        WalkSound();
        SetAnimationRun(true);
    }

    // Stop playing the walk sound and animation
    public void StopWalk()
    {
        StopWalkSound();
        SetAnimationRun(false);
    }

    // Play the jump sound and animation
    public void Jump()
    {
        JumpSound();
        SetAnimationJump(true);
    }

    // Stop playing the jump sound and animation
    public void StopJump()
    {
        StopJumpSound();
        SetAnimationJump(false);
    }

    // Play the fall sound and animation
    public void Fall()
    {
        FallSound();
        SetAnimationFall(true);
    }

    // Stop playing the fall sound and animation
    public void StopFall()
    {
        StopFallSound();
        SetAnimationFall(false);
    }

    // Play the walk sound
    public void WalkSound()
    {
        if (audioSource == null || walk == null) return;

        // If a sound for walking is already playing, return
        if (audioSource.isPlaying && isWalking) return;

        isWalking = true;
        audioSource.clip = walk;
        audioSource.Play();
    }

    // Stop playing the walk sound
    public void StopWalkSound()
    {
        if (audioSource == null || walk == null) return;

        // The walking sound need to be played
        if (!audioSource.isPlaying || !isWalking) return;

        isWalking = false;
        audioSource.clip = null;
        audioSource.Stop();
    }

    // Play the jump sound
    public void JumpSound()
    {
        if (audioSource == null || jump == null) return;

        // If a sound for jumping is already playing, return
        if (audioSource.isPlaying && isJumping) return;

        isJumping = true;
        audioSource.clip = jump;
        audioSource.Play();
    }

    // Stop playing the jump sound
    public void StopJumpSound()
    {
        if (audioSource == null || jump == null) return;

        // The jump sound need to be played
        if (!audioSource.isPlaying || !isJumping) return;

        isJumping = false;
        audioSource.clip = null;
        audioSource.Stop();
    }

    // Play the fall
    public void FallSound()
    {
        if (audioSource == null || fall == null) return;

        // If a sound for falling is already playing, return
        if (audioSource.isPlaying && isFalling) return;

        isFalling = true;
        audioSource.clip = fall;
        audioSource.Play();
    }

    // Stop playing the fall
    public void StopFallSound()
    {
        if (audioSource == null || fall == null) return;

        // The fall sound need to be played
        if (!audioSource.isPlaying || !isFalling) return;

        isFalling = false;
        audioSource.clip = null;
        audioSource.Stop();
    }

    // Set the jump animation variable to the one given
    private void SetAnimationJump(bool value)
    {
        if (!value || playerAnimator == null) return;
        playerAnimator.Play("Player_Jump");
    }

    // Set the fall animation variable to the one given
    private void SetAnimationFall(bool value)
    {
        if (!value || playerAnimator == null) return;
        playerAnimator.Play("Player_Fall");
    }

    // Set the run animation variable to the one given
    private void SetAnimationRun(bool val)
    {
        if (playerAnimator == null) return;
        Debug.Log($"Is running : {val}");
        playerAnimator.SetBool("IsRunning", val);
    }
}
