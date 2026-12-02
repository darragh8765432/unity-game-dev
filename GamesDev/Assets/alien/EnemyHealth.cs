using UnityEngine;


public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health = 100f;
  

    public void TakeDamage(int damage)
    {
        health = Mathf.Max(0f, health - damage);


        if (health <= 0)
        {
            Destroy(gameObject);
        }
      
    }
}
