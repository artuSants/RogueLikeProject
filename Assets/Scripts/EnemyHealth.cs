using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float health = 100f;
    public float currentHealth;
    public FloatingHealth healthBar;
    private float expOnDeath = 15f;

    private bool isDead = false;

    private void Awake()
    {
        healthBar = GetComponentInChildren<FloatingHealth>();
    }
    void OnEnable()
    {
        currentHealth = health;
        isDead = false;

        if(healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, health);
        }
    }
    void Start()
    {
        if(healthBar == null)
        {
            healthBar = GetComponentInChildren<FloatingHealth>();
        }
    }
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if(healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, health);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        LevelSystem.Instance.GainExp(expOnDeath);

        EnemyPool.Instance.ReturnEnemy(gameObject);
    }
}