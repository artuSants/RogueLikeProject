using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public FloatingHealth healthBar;
    public GameOver gameOver;

    private void Awake()
    {

        healthBar = GetComponentInChildren<FloatingHealth>();
    }
    void Start()
    {
        if (gameOver == null)
        {
            gameOver = FindFirstObjectByType<GameOver>();
        }
        StatsManager.Instance.currentHealth = StatsManager.Instance.maxHealth;
        healthBar.UpdateHealthBar(StatsManager.Instance.currentHealth, StatsManager.Instance.maxHealth);
    }
    public void TakeDamage(float amount)
    {
        Debug.Log($"PlayerHealth.TakeDamage called with {amount}");
        StatsManager.Instance.currentHealth -= amount;
        healthBar.UpdateHealthBar(StatsManager.Instance.currentHealth, StatsManager.Instance.maxHealth);
        if (StatsManager.Instance.currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        gameOver.GameOverScreen();
    }
}