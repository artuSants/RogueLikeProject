using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;

    public float currentHealth;
    public FloatingHealth healthBar;
    private float expOnDeath = 15f;

    private void Awake()
    {

        healthBar = GetComponentInChildren<FloatingHealth>();
    }
    void Start()
    {
        currentHealth = health;
        healthBar.UpdateHealthBar(currentHealth, health);
    }
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        healthBar.UpdateHealthBar(currentHealth, health);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        LevelSystem.Instance.GainExp(expOnDeath);

        Destroy(gameObject);
    }
}