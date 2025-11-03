using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    private float health = 30f;
    public float currentHealth;

    private FloatingHealth healthBar;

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
        Debug.Log($"PlayerHealth.TakeDamage called with {amount}");
        currentHealth -= amount;
        healthBar.UpdateHealthBar(currentHealth, health);
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}