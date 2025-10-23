using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 75f;

    private float currentHealth;

    void Start()
    {
        currentHealth = health;
    }
    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0)
        {
            return;
        }
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}