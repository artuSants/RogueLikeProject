using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    private float health = 30f;
    public float currentHealth;

    public FloatingHealth healthBar;
    public float invulnerability = 1.5f;
    private bool isInvulnerable = false;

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
        if (isInvulnerable)
        {
            return;
        }
        currentHealth -= amount;
        healthBar.UpdateHealthBar(currentHealth, health);
        if (currentHealth <= 0)
        {
            Die();
        }
        // else
        // {
        //     StartCoroutine(InvulnerabilityCoroutine());
        // }
    }

    private void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    // private IEnumerator InvulnerabilityCoroutine()
    // {
    //     isInvulnerable = true;


    //     yield return new WaitForSeconds(invulnerability);

    //     isInvulnerable = false;

    // }
}