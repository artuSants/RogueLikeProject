using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Dados")]
    public EnemyStatsSO stats;

    private Transform target;
    private NavMeshAgent navMeshAgent;
    private float effectiveDamage;

    [Header("Rotação")]
    public float rotationSpeed = 10f;

    [Header("Performance")]
    [Tooltip("Intervalo (s) entre atualizações de destino/velocidade do NavMeshAgent. SetDestination todo frame, com dezenas de agentes, é um dos maiores custos de CPU.")]
    public float pathUpdateInterval = 0.25f;
    private float pathUpdateTimer = 0f;

    void Awake()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) target = p.transform;

        navMeshAgent = GetComponent<NavMeshAgent>();

        if (navMeshAgent != null)
        {
            navMeshAgent.updateRotation = false;
            navMeshAgent.updateUpAxis = true;
        }
    }

    void OnEnable()
    {
        // Desloca a fase do throttle de cada zumbi para os recálculos
        // não acontecerem todos no mesmo frame.
        pathUpdateTimer = Random.Range(0f, pathUpdateInterval);

        if (stats != null)
        {
            // 1. Cálculo de Velocidade (Já existia, só adaptei para o novo formato simplificado)
            float speedMultiplier = 1f;
            float damageMultiplier = 1f; // NOVO

            if (StatsManager.Instance != null)
            {
                speedMultiplier = StatsManager.Instance.GetEnemySpeedMultiplier();
                damageMultiplier = StatsManager.Instance.GetEnemyDamageMultiplier(); // NOVO
            }

            // Aplica velocidade
            if (navMeshAgent != null)
            {
                navMeshAgent.speed = stats.baseMoveSpeed * speedMultiplier;
            }

            // NOVO: Calcula e guarda o dano final deste zumbi
            effectiveDamage = stats.damage * damageMultiplier;
            
            // Debug para você conferir se está subindo
            // Debug.Log($"[Zumbi] Dano Base: {stats.damage} | Multi: {damageMultiplier} | Final: {effectiveDamage}");
        }
        // Tenta posicionar no NavMesh assim que nasce
        if (navMeshAgent != null)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 3.0f, NavMesh.AllAreas))
            {
                navMeshAgent.Warp(hit.position);
                navMeshAgent.enabled = true;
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
        }
    }

    void Update()
    {
        if (target == null || navMeshAgent == null || stats == null || !navMeshAgent.enabled) return;

        // --- DESTINO E VELOCIDADE (COM THROTTLE) ---
        // SetDestination dispara um cálculo de caminho (pathfinding). Fazer isso
        // todo frame para cada zumbi era um custo enorme com a horda cheia.
        // Agora cada agente só recalcula a cada pathUpdateInterval segundos,
        // com um deslocamento aleatório inicial para não sincronizar a horda.
        pathUpdateTimer -= Time.deltaTime;
        if (pathUpdateTimer <= 0f)
        {
            pathUpdateTimer = pathUpdateInterval;

            float globalMultiplier = 1f;
            if (StatsManager.Instance != null)
            {
                globalMultiplier = StatsManager.Instance.GetEnemySpeedMultiplier();
            }

            // Não existe aceleração local. A velocidade é definida pelo relógio do jogo.
            navMeshAgent.speed = stats.baseMoveSpeed * globalMultiplier;
            navMeshAgent.SetDestination(target.position);
        }

        // --- LÓGICA DE ROTAÇÃO (Mantida igual) ---
        Vector3 directionToTarget = target.position - transform.position;
        directionToTarget.y = 0; 

        if (directionToTarget != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(directionToTarget);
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
                playerHealth.TakeDamage(effectiveDamage);
            }
        }
    }
}