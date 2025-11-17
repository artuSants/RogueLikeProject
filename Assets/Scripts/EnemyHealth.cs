using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Dados do Inimigo")]
    public EnemyStatsSO stats; // ARRASTE O DATA AQUI NO PREFAB

    // Variáveis de controle runtime
    private float currentHealth;
    private FloatingHealth healthBar;
    public EnemyAnimation characterAnimation;
    public float deathAnimationDuration = 2.3f;
    private bool isDead = false;

    private void Awake()
    {
        healthBar = GetComponentInChildren<FloatingHealth>();
        
        // MUDANÇA: Pegamos a referência aqui, uma vez só
        characterAnimation = GetComponent<EnemyAnimation>();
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

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, stats.maxHealth);
        }

        // 1. Re-liga o script de movimento
        GetComponent<EnemyController>().enabled = true;

        // 2. Re-liga o colisor
        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col != null) 
            col.enabled = true;

        // 3. Devolve o controle para a física (DESLIGA o Kinematic)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) 
            rb.isKinematic = false;
    }

    // Start removido pois a lógica já está no Awake/OnEnable

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, stats.maxHealth);
        }

        if (currentHealth <= 0)
        {
            isDead = true;
            StartCoroutine(DieSequence());
        }
    }
    private IEnumerator DieSequence()
    {
        // 1. Pega as referências
        Rigidbody rb = GetComponent<Rigidbody>();
        CapsuleCollider col = GetComponent<CapsuleCollider>();

        // 2. Zera a velocidade (ANTES de mudar o Kinematic)
        if (rb != null) 
        {
            rb.linearVelocity = Vector3.zero;
        }

        // 3. Tira o controle da física (LIGA o Kinematic)
        if (rb != null) 
        {
            rb.isKinematic = true;
        }

        // 4. Desliga o colisor
        if (col != null) col.enabled = false;

        // 5. Chama a animação
        if (characterAnimation != null)
        {
            characterAnimation.PlayDeath();
        }

        // 6. Desativa o script de movimento
        GetComponent<EnemyController>().enabled = false;

        // 7. Dá o XP
        if (LevelSystem.Instance != null)
            LevelSystem.Instance.GainExp(stats.expOnDeath);

        // 8. Espera
        yield return new WaitForSeconds(deathAnimationDuration);

        // 9. Retorna ao Pool
        EnemyPool.Instance.ReturnEnemy(gameObject);
    }
    
}