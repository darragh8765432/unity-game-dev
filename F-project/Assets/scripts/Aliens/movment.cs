
using UnityEngine;

public class Follow : MonoBehaviour
{
    [Header("Enemy Settings")]
    public Transform player;
    public float speed = 2f;
    public float detectionRange = 5f;

    [Header("Animation")]
    public Animator animator;

    private bool playerDetected = false;

    void Update()
    {
        if (player == null)
            return;

        // Calculate the distance between the enemy and player
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Detect the player when they enter range
        if (distance <= detectionRange)
        {
            playerDetected = true;
        }

        // Follow the player after detection
        if (playerDetected)
        {
            if (distance > 0.5f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    player.position,
                    speed * Time.deltaTime
                );

                // Start walking animation
                if (animator != null)
                {
                    animator.SetBool("isWalking", true);
                }
            }
            else
            {
                // Stop when close to the player
                if (animator != null)
                {
                    animator.SetBool("isWalking", false);
                }
            }
        }
    }
}

 