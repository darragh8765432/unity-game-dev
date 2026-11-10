
using UnityEngine;

public class Follow : MonoBehaviour
{
    [Header("Enemy Settings")]
    public Transform player;
    public float speed = 2f;
    public float detectionRange = 5f;
    public float stoppingDistance = 0.5f;

    [Header("Animation")]
    public Animator animator;

    private bool playerDetected = false;

    void Start()
    {
        // Automatically find the alien's Animator
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogWarning("Alien Animator not found!");
        }
    }

    void Update()
    {
        if (player == null)
            return;

        // Check distance to player
        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Detect player
        if (distance <= detectionRange)
        {
            playerDetected = true;
        }

        // Check whether alien should walk
        bool isMoving = playerDetected &&
                        distance > stoppingDistance;

        // Move towards player
        if (isMoving)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime
            );
        }

        // Control walking animation
        if (animator != null)
        {
            animator.SetBool("IsWalking", isMoving);
        }
    }
}
