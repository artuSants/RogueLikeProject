using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Dados do Inimigo")]
    public EnemyStatsSO stats;

    [Header("Configurações de Morte")]
    public float deathAnimationDuration = 2.3f;

    [Header("Sons")]
    public AudioClip hitSound;
    public AudioClip deathSound;

    // --- Variáveis de Controle ---
    private float currentHealth;
    private float effectiveMaxHealth;
    private FloatingHealth healthBar;
    private EnemyAnimation enemyAnimation;

    // MUDANÇA: Tornamos 'isDead' público para o script de mira checar
    public bool isDead { get; private set; } = false;

    // MUDANÇA: Pegamos todos os componentes no Awake
    private Rigidbody rb;
    private CapsuleCollider col;
    private EnemyController enemyController;
    private UnityEngine.AI.NavMeshAgent navAgent;

    private void Awake()
    {
        // Pega componentes uma vez só para economizar performance
        healthBar = GetComponentInChildren<FloatingHealth>();
        // Tenta pegar o EnemyAnimation no próprio objeto ou nos filhos (muitos prefabs colocam o script no filho)
        enemyAnimation = GetComponent<EnemyAnimation>();
        if (enemyAnimation == null)
        {
            enemyAnimation = GetComponentInChildren<EnemyAnimation>();
        }
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        enemyController = GetComponent<EnemyController>();
        navAgent = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    // OnEnable é chamado TODA VEZ que o zumbi sai do Pool
    void OnEnable()
    {
        if (stats == null)
        {
            Debug.LogError("Faltou o EnemyStatsSO no inimigo: " + gameObject.name);
            return;
        }
        // Compute effective max health using global scaling (keeps ScriptableObject unchanged)
        float multiplier = 1f;
        if (StatsManager.Instance != null)
        {
            multiplier = StatsManager.Instance.GetEnemyHealthMultiplier();
        }
        effectiveMaxHealth = stats.maxHealth * multiplier;

        // --- SEÇÃO DE RESET (A MAIS IMPORTANTE) ---
        currentHealth = effectiveMaxHealth;
        isDead = false;

        // Resetar Componentes Físicos/Lógicos
        if (enemyController != null) enemyController.enabled = true;
        if (col != null) col.enabled = true;
        if (rb != null) rb.isKinematic = false; // "Ressuscita" a física

        // Atualiza a Barra de Vida
        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, effectiveMaxHealth);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return; // Se já está morrendo, ignora

        if (hitSound != null)
        {
            // Cria um som temporário na posição do zumbi
            // O 1.0f é o volume (100%)
            AudioSource.PlayClipAtPoint(hitSound, transform.position, 1.0f);
        }

        currentHealth -= amount;

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, effectiveMaxHealth);
        }

        if (currentHealth <= 0)
        {
            // Trava para não chamar a corrotina várias vezes
            isDead = true;
            StartCoroutine(DieSequence());
        }
    }

    // A Corrotina de Morte com a ORDEM CORRETA
    private IEnumerator DieSequence()
    {
        // 1. DESLIGA A IA IMEDIATAMENTE
        if (enemyController != null) enemyController.enabled = false;

        // 2. DESLIGA O COLISOR
        if (col != null) col.enabled = false;

        // 3. PARA O MOVIMENTO (FÍSICA)
        // (A ordem aqui é crucial)
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero; // Zera a velocidade
            rb.isKinematic = true; // DEPOIS desliga a física
        }

        // 3.5 Para o NavMeshAgent se existir (impede que o Agent continue movendo o transform)
        if (navAgent != null)
        {
            navAgent.isStopped = true;
            navAgent.ResetPath();
            navAgent.enabled = false;
        }
        if (deathSound != null)
        {
            // Toca no local da morte com volume 1.0
            AudioSource.PlayClipAtPoint(deathSound, transform.position, 1.0f);
        }
        // 4. TOCA A ANIMAÇÃO
        if (enemyAnimation != null)
        {
            enemyAnimation.PlayDeath();
            // Também garante que qualquer Root Motion não mova o transform durante a morte
            if (enemyAnimation.animator != null)
            {
                enemyAnimation.animator.applyRootMotion = false;
            }
        }

        // 5. DÁ O XP
        if (LevelSystem.Instance != null)
            LevelSystem.Instance.GainExp(stats.expOnDeath);

        // 5.5 Registra a kill nas estatísticas persistentes (meta-progressão)
        MetaProgression.RecordKill();

        // 6. ESPERA A ANIMAÇÃO
        yield return new WaitForSeconds(deathAnimationDuration);

        // 7. DEVOLVE AO POOL
        EnemyPool.Instance.ReturnEnemy(gameObject);
    }
}