using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Dados do Inimigo")]
    public EnemyStatsSO stats; // ARRASTE O DATA AQUI NO PREFAB

    // Variáveis de controle runtime
    private float currentHealth;
    private FloatingHealth healthBar;
    private bool isDead = false;

    private void Awake()
    {
        healthBar = GetComponentInChildren<FloatingHealth>();
    }

    void OnEnable()
    {
        if (stats == null)
        {
            Debug.LogError("Faltou atribuir o EnemyStatsSO no inimigo: " + gameObject.name);
            return;
        }

        // Inicializa a vida baseada no ScriptableObject
        currentHealth = stats.maxHealth;
        isDead = false;

        if(healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, stats.maxHealth);
        }
    }

    // Start removido pois a lógica já está no Awake/OnEnable

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if(healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, stats.maxHealth);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true; // Previne chamar Die várias vezes
        
        // Pega o XP do ScriptableObject
        if(LevelSystem.Instance != null) 
             LevelSystem.Instance.GainExp(stats.expOnDeath);

        EnemyPool.Instance.ReturnEnemy(gameObject);
    }
}