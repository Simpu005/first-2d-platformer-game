using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementAudio : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource movementAudioSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip runSound;

    [Header("Settings")]
    [SerializeField] private float movementThreshold = 0.1f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        movementAudioSource.clip = runSound;
        movementAudioSource.loop = true;
    }

    private void FixedUpdate()
    {
        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > movementThreshold;

        if (isMoving)
        {
            if (!movementAudioSource.isPlaying)
                movementAudioSource.Play();
        }
        else
        {
            if (movementAudioSource.isPlaying)
                movementAudioSource.Pause();
        }
    }
}