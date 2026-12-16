using UnityEngine;

// Script for 3rd person camera following the player
// ALSO holds camera controls
public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTarget;

    // Normal camera position
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);

    // Camera position when paused
    [SerializeField] private Vector3 pauseOffset = new Vector3(0f, 2f, -3f);

    [SerializeField] private float smoothTime = 0.25f;

    private float ROT_INCREMENT = 90f;

    private Vector3 velocity = Vector3.zero;
    private float currentRotation = 0f;

    // Tracks whether the game is paused
    public bool isPaused = false;

    private void Update()
    {
        // Toggle pause when Escape is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isPaused = !isPaused;
        }

        // ROTATE INPUT
        if (!isPaused)
        {
            if (Input.GetKeyDown(KeyCode.LeftBracket))
            {
                currentRotation -= ROT_INCREMENT;
            }

            if (Input.GetKeyDown(KeyCode.RightBracket))
            {
                currentRotation += ROT_INCREMENT;
            }
        }
    }

    private void LateUpdate()
    {
        // Decide which offset to use
        Vector3 targetOffset;

        if (isPaused)
        {
            targetOffset = pauseOffset;
        }
        else
        {
            targetOffset = offset;
        }

        // Rotate offset around player
        Quaternion rotation = Quaternion.Euler(0f, currentRotation, 0f);
        Vector3 rotatedOffset = rotation * targetOffset;

        Vector3 targetPosition = cameraTarget.position + rotatedOffset;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );

        transform.LookAt(cameraTarget);
    }

    // Allows other scripts to check pause state
    public bool IsPaused()
    {
        return isPaused;
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }
}