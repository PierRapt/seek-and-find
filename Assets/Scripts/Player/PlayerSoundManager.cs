using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    public static PlayerSoundManager Instance { get; private set; }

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
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Play the walk sound
    public void Walk()
    {
        // If a sound for walking is already playing, return
        if (audioSource.isPlaying && isWalking) return;

        isWalking = true;
        audioSource.clip = walk;
        audioSource.Play();
    }

    // Stop playing the walk sound
    public void StopWalk()
    {
        // The walking sound need to be played
        if (!audioSource.isPlaying || !isWalking) return;

        isWalking = false;
        audioSource.clip = null;
        audioSource.Stop();
    }

    // Play the jump sound
    public void Jump()
    {
        // If a sound for jumping is already playing, return
        if (audioSource.isPlaying && isJumping) return;

        isJumping = true;
        audioSource.clip = jump;
        audioSource.Play();
    }

    // Stop playing the jump sound
    public void StopJump()
    {
        // The jump sound need to be played
        if (!audioSource.isPlaying || !isJumping) return;

        isJumping = false;
        audioSource.clip = null;
        audioSource.Stop();
    }

    // Play the fall sound
    public void Fall()
    {
        // If a sound for falling is already playing, return
        if (audioSource.isPlaying && isFalling) return;

        isFalling = true;
        audioSource.clip = fall;
        audioSource.Play();
    }

    // Stop playing the fall sound
    public void StopFalling()
    {
        // The fall sound need to be played
        if (!audioSource.isPlaying || !isFalling) return;

        isFalling = false;
        audioSource.clip = null;
        audioSource.Stop();
    }
}
