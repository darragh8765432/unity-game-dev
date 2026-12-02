
using UnityEngine;

public class Follow : MonoBehaviour
{
    [Header("Enemy Settings")]
    public Transform player;
    public float speed = 2f;
    public float detectionRange = 5f;
    public float stoppingDistance = 0.5f;
    public float attackRange = 1f;
    public float attackCooldown = 1f;
    public int attackDamage = 10;

    [Header("Animation")]
    public Animator animator;

    private bool playerDetected = false;
    private float nextAttackTime;
    public PlayerHealth playerHealth;

    void Start()
    {
        if (GetComponent<EnemyHealth>() == null)
        {
            gameObject.AddComponent<EnemyHealth>();
        }

        // Automatically find the alien's Animator
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (animator == null)
        {
            Debug.LogWarning("Alien Animator not found!");
        }

        FindPlayerHealth();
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

        if (distance <= attackRange && Time.time >= nextAttackTime)
        {
            Attack();
        }
    }

    private void FindPlayerHealth()
    {
        if (playerHealth == null && player != null)
        {
            playerHealth = player.GetComponentInChildren<PlayerHealth>();
        }
    }

    public void Attack()
    {
        FindPlayerHealth();

        if (playerHealth == null)
        {
            Debug.LogWarning("PlayerHealth was not found.", this);
            return;
        }

        playerHealth.TakeDamage(attackDamage);
        nextAttackTime = Time.time + attackCooldown;
    }

}
