using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Clips (Use Single-Step Sounds)")]
    public AudioClip walkStepClip;
    public AudioClip runStepClip;
    public AudioClip jumpClip;

    [Header("Speed & Step Timing")]
    [Tooltip("Walk is 3, Sprint is 5. 4.0 cleanly separates them.")]
    public float runSpeedThreshold = 4.0f;
    public float walkStepInterval = 0.55f;
    public float runStepInterval = 0.35f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public LayerMask groundMask;
    public float groundCheckRadius = 0.3f;

    private CharacterController controller;
    private AudioSource stepSource;
    private AudioSource jumpSource;
    private Vector3 lastPosition;
    private float stepTimer;
    private bool wasGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Use the existing AudioSource for footsteps
        stepSource = GetComponent<AudioSource>();
        stepSource.playOnAwake = false;
        stepSource.loop = false;

        // Create a second dedicated AudioSource for jumping so it never cuts off footsteps
        jumpSource = gameObject.AddComponent<AudioSource>();
        jumpSource.playOnAwake = false;
        jumpSource.loop = false;

        lastPosition = transform.position;
    }

    void Update()
    {
        bool isGrounded = CheckGrounded();
        HandleJumpSound(isGrounded);
        HandleFootstepSound(isGrounded);

        wasGrounded = isGrounded;
    }

    bool CheckGrounded()
    {
        if (groundCheck != null)
        {
            return Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);
        }
        return controller.isGrounded;
    }

    void HandleFootstepSound(bool isGrounded)
    {
        // Calculate true horizontal distance moved this frame
        Vector3 currentPos = transform.position;
        Vector3 horizontalMove = new Vector3(currentPos.x - lastPosition.x, 0f, currentPos.z - lastPosition.z);
        float actualSpeed = horizontalMove.magnitude / Time.deltaTime;
        lastPosition = currentPos;

        // Strictly require real movement (> 0.5f) and being grounded
        if (isGrounded && actualSpeed > 0.5f)
        {
            bool isRunning = actualSpeed >= runSpeedThreshold;
            float currentInterval = isRunning ? runStepInterval : walkStepInterval;
            AudioClip targetClip = (isRunning && runStepClip != null) ? runStepClip : walkStepClip;

            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f && targetClip != null)
            {
                // Stop any previous long clip so walk and run never overlap
                stepSource.Stop();
                stepSource.clip = targetClip;
                stepSource.pitch = Random.Range(0.95f, 1.05f);
                stepSource.Play();

                stepTimer = currentInterval;
            }
        }
        else
        {
            // Immediately stop footsteps when standing still or in mid-air
            if (stepSource.isPlaying)
            {
                stepSource.Stop();
            }
            stepTimer = 0.05f;
        }
    }

    void HandleJumpSound(bool isGrounded)
    {
        bool jumpPressed = (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) ||
                           (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);

        if (wasGrounded && jumpPressed && jumpClip != null)
        {
            jumpSource.PlayOneShot(jumpClip);
        }
    }
}
