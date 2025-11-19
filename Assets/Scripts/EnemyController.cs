using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Dados")]
    public EnemyStatsSO stats;

    private Transform target;

    // Controle de velocidade
    private float currentSpeed;
    private float effectiveBaseSpeed;
    private float effectiveMaxSpeed;

    [Header("Aceleração do Movimento")]
    [Tooltip("Quanto tempo (segundos) leva para ir da velocidade base até a máxima")]
    public float accelTime = 5f; // Aumente para demorar mais a ficar rápido

    private NavMeshAgent navMeshAgent;

    [Header("Rotação")]
    public float rotationSpeed = 10f; // Velocidade de interpolação da rotação (Slerp)

    void Awake()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) target = p.transform;

        navMeshAgent = GetComponent<NavMeshAgent>();

        if (navMeshAgent != null)
        {
            // Importante: Deixa o script controlar a rotação e a atualização de posição
            navMeshAgent.updateRotation = false;
            navMeshAgent.updateUpAxis = true;

            // DICA: No Inspector, coloque a Acceleration do NavMeshAgent em 100 ou mais
            // para ele não "derrapar" fisicamente. Nós controlamos a velocidade via script.
        }
    }

    void OnEnable()
    {
        if (stats != null)
        {
            float speedMultiplier = 1f;
            if (StatsManager.Instance != null)
            {
                speedMultiplier = StatsManager.Instance.GetEnemySpeedMultiplier();
            }

            // Define velocidades iniciais e finais
            effectiveBaseSpeed = stats.baseMoveSpeed * speedMultiplier;
            effectiveMaxSpeed = stats.maxSpeed * speedMultiplier;

            // --- ADICIONE ESTAS LINHAS ---
            Debug.Log($"[DEBUG ZUMBI] Stats Base: {stats.baseMoveSpeed}");
            Debug.Log($"[DEBUG ZUMBI] Multiplier: {speedMultiplier}");
            Debug.Log($"[DEBUG ZUMBI] Velocidade Inicial REAL: {effectiveBaseSpeed}");
            // -----------------------------
            // COMEÇA LENTO: Reseta a velocidade para a base
            currentSpeed = effectiveBaseSpeed;
        }

        if (navMeshAgent != null)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 3.0f, NavMesh.AllAreas))
            {
                navMeshAgent.Warp(hit.position);
                navMeshAgent.enabled = true;
                navMeshAgent.speed = currentSpeed;
            }
            else
            {
                navMeshAgent.enabled = false;
                StartCoroutine(TryEnableAgentLater());
            }
        }
    }

    private System.Collections.IEnumerator TryEnableAgentLater()
    {
        yield return new WaitForSeconds(0.2f);
        if (navMeshAgent == null) yield break;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 5f, NavMesh.AllAreas))
        {
            navMeshAgent.Warp(hit.position);
            navMeshAgent.enabled = true;
            navMeshAgent.speed = currentSpeed;
        }
    }

    void Update()
    {
        if (target == null || navMeshAgent == null || stats == null || !navMeshAgent.enabled) return;

        // 1. Mover o Agente
        navMeshAgent.SetDestination(target.position);

        // 2. Lógica de Aceleração (Linear ao longo do tempo)
        if (currentSpeed < effectiveMaxSpeed)
        {
            // Aumenta a velocidade suavemente
            currentSpeed += (effectiveMaxSpeed - effectiveBaseSpeed) / accelTime * Time.deltaTime;
        }

        // Aplica a velocidade calculada ao agente
        navMeshAgent.speed = currentSpeed;

        // 3. Lógica de Rotação (A CORREÇÃO DA "DERRAPAGEM")
        // Em vez de olhar para a 'velocity' (que causa inércia), olhamos para o alvo
        Vector3 directionToTarget = target.position - transform.position;
        directionToTarget.y = 0; // Ignora altura

        if (directionToTarget != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
            // Gira suavemente, mas focado no alvo
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            var playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null && stats != null)
            {
                playerHealth.TakeDamage(stats.damage);
            }
        }
    }
}