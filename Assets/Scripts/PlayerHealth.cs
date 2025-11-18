using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public FloatingHealth healthBar;
    public GameOver gameOver;

    private CharacterAnimation characterAnimation;
    public float deathAnimationDuration = 2.3f;
    public bool isDead { get; private set; } = false;

    private void Awake()
    {

        healthBar = GetComponentInChildren<FloatingHealth>();
    }
    void Start()
    {
        characterAnimation = GetComponent<CharacterAnimation>();

        StatsManager.Instance.currentHealth = StatsManager.Instance.maxHealth;
        healthBar.UpdateHealthBar(StatsManager.Instance.currentHealth, StatsManager.Instance.maxHealth);
    }
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        Debug.Log($"PlayerHealth.TakeDamage called with {amount}");
        StatsManager.Instance.currentHealth -= amount;
        healthBar.UpdateHealthBar(StatsManager.Instance.currentHealth, StatsManager.Instance.maxHealth);
        if (StatsManager.Instance.currentHealth <= 0)
        {
            isDead = true;
            StartCoroutine(DieSequence());
        }
    }

    private IEnumerator DieSequence()
    {
        // 1. Toca a animação de morte
        Rigidbody rb = GetComponent<Rigidbody>();
        CapsuleCollider col = GetComponent<CapsuleCollider>();

        // 1. Para o movimento imediatamente
        if (rb != null) rb.linearVelocity = Vector3.zero;

        // 2. Trava o personagem no lugar e impede que física (inimigos) o mova
        if (rb != null) rb.isKinematic = true;

        // 3. Desativa o collider (para inimigos passarem por cima)
        if (col != null) col.enabled = false;

        if (characterAnimation != null)
        {
            characterAnimation.PlayDeath();
        }

        // 2. Desativa outros scripts (para parar de andar/atirar)
        GetComponent<MovementController>().enabled = false;
        GetComponent<ShootController>().enabled = false;

        // 3. Espera o tempo da animação
        yield return new WaitForSeconds(deathAnimationDuration);

        // 4. Mostra a tela de Game Over (SÓ DEPOIS de esperar)
        GameOver.Instance.ShowGameOverScreen();
    } 
}