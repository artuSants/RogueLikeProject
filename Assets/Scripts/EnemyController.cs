using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Dados")]
    public EnemyStatsSO stats; // O mesmo arquivo que está no Health

    private Transform target;
    
    // Variáveis internas para a lógica de aceleração
    private float currentSpeed;
    private float effectiveBaseSpeed;
    private float effectiveMaxSpeed;
    [Header("Acceleration")]
    [Tooltip("Time in seconds it takes to ramp from baseMoveSpeed to maxSpeed")]
    public float accelTime = 3f;
    [Tooltip("If true, set NavMeshAgent.acceleration and let the agent handle speed smoothing. Otherwise we lerp currentSpeed manually.")]
    public bool useAgentAcceleration = false;

    private NavMeshAgent navMeshAgent;
    [Header("Movement")]
    [Tooltip("Degrees per second the enemy can rotate to face the target")]
    public float rotationSpeed = 720f;
    [Tooltip("If true, use NavMeshAgent rotation disabled and rotate manually for smoother control")]
    public bool manualRotation = true;

    void Awake()
    {
        // Tenta achar player com tag, se falhar tenta achar objeto com nome "Player"
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if(p != null) target = p.transform;
        
        navMeshAgent = GetComponent<NavMeshAgent>();
        if (navMeshAgent != null && manualRotation)
        {
            // We'll handle rotation manually so we can control speed and avoid slow agent turn
            navMeshAgent.updateRotation = false;
        }
    }

    void OnEnable()
    {
        if (stats != null)
        {
            // Compute effective speeds using global scaling (keeps ScriptableObject unchanged)
            float speedMultiplier = 1f;
            if (StatsManager.Instance != null)
            {
                speedMultiplier = StatsManager.Instance.GetEnemySpeedMultiplier();
            }
            effectiveBaseSpeed = stats.baseMoveSpeed * speedMultiplier;
            effectiveMaxSpeed = stats.maxSpeed * speedMultiplier;

            // Reinicia a velocidade baseada no Stats original escalado
            currentSpeed = effectiveBaseSpeed;
        }

        if (navMeshAgent != null)
        {
            // Try to place the agent onto the NavMesh before enabling it. If the
            // transform is not close enough to the NavMesh, enabling the agent
            // causes the runtime error: "Failed to create agent because it is not close enough to the NavMesh"
            NavMeshHit hit;
            const float sampleRange = 2.0f;
            if (NavMesh.SamplePosition(transform.position, out hit, sampleRange, NavMesh.AllAreas))
            {
                navMeshAgent.Warp(hit.position);
                navMeshAgent.enabled = true;
                navMeshAgent.speed = currentSpeed;
            }
            else
            {
                // Not on NavMesh yet — keep disabled and try enabling later (no immediate warning)
                navMeshAgent.enabled = false;
                StartCoroutine(TryEnableAgentLater());
            }
        }
    }

    private System.Collections.IEnumerator TryEnableAgentLater()
    {
        int attempts = 8;
        float delay = 0.25f;
        for (int i = 0; i < attempts; i++)
        {
            yield return new WaitForSeconds(delay);
            if (navMeshAgent == null) yield break;

            NavMeshHit hit;
            // Try a slightly larger radius when retrying
            if (NavMesh.SamplePosition(transform.position, out hit, 6f, NavMesh.AllAreas))
            {
                navMeshAgent.Warp(hit.position);
                navMeshAgent.enabled = true;
                navMeshAgent.speed = currentSpeed;
                yield break;
            }
        }

        Debug.LogWarning($"EnemyController: failed to enable NavMeshAgent after retries for '{gameObject.name}'. Enemy will remain non-navmesh.");
    }

    void Update()
    {
        if (target == null || navMeshAgent == null || stats == null) return;

        if (navMeshAgent.enabled && navMeshAgent.isOnNavMesh)
        {
            navMeshAgent.SetDestination(target.position);
            if (useAgentAcceleration)
            {
                // Let the agent accelerate towards the target speed using its built-in acceleration
                navMeshAgent.speed = effectiveMaxSpeed;
                // compute a sensible acceleration if accelTime > 0
                if (accelTime > 0f)
                {
                    float neededAccel = Mathf.Abs(effectiveMaxSpeed - effectiveBaseSpeed) / Mathf.Max(0.01f, accelTime);
                    navMeshAgent.acceleration = neededAccel;
                }
            }
            else
            {
                // Smoothly move currentSpeed toward effectiveMaxSpeed over accelTime seconds
                if (accelTime > 0f)
                {
                    float deltaPerSecond = Mathf.Abs(effectiveMaxSpeed - effectiveBaseSpeed) / accelTime;
                    currentSpeed = Mathf.MoveTowards(currentSpeed, effectiveMaxSpeed, deltaPerSecond * Time.deltaTime);
                }
                else
                {
                    currentSpeed = effectiveMaxSpeed;
                }

                navMeshAgent.speed = currentSpeed; // Aplica a velocidade atualizada
            }
            // Smooth rotation: prefer agent velocity (movement direction), fallback to vector to target
            if (manualRotation)
            {
                Vector3 desiredDir = navMeshAgent.velocity.sqrMagnitude > 0.01f ? navMeshAgent.velocity : (target.position - transform.position);
                desiredDir.y = 0f;
                if (desiredDir.sqrMagnitude > 0.0001f)
                {
                    Quaternion desiredRot = Quaternion.LookRotation(desiredDir);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRot, rotationSpeed * Time.deltaTime);
                }
            }
        }
        else
        {
            // Lógica fora do Navmesh: use rotação suave em vez de LookAt para controle de velocidade
            Vector3 desiredDir = (target.position - transform.position);
            desiredDir.y = 0f;
            if (desiredDir.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRot = Quaternion.LookRotation(desiredDir);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRot, rotationSpeed * Time.deltaTime);
            }

            transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

            // Tenta encontrar o Navmesh
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {
                navMeshAgent.enabled = true;      
                navMeshAgent.Warp(hit.position);  
                navMeshAgent.speed = currentSpeed; 
            }
        }

        // Aumenta a velocidade localmente (sem alterar o arquivo original)
        // If not using agent acceleration and not already at max, continue to ensure we approach max speed
        if (!useAgentAcceleration && stats != null)
        {
            if (currentSpeed < effectiveMaxSpeed)
            {
                // MoveTowards above already updates currentSpeed while agent.enabled; this is a safety for the fallback path
                float deltaPerSecond = (accelTime > 0f) ? Mathf.Abs(effectiveMaxSpeed - effectiveBaseSpeed) / accelTime : Mathf.Abs(effectiveMaxSpeed - effectiveBaseSpeed);
                currentSpeed = Mathf.MoveTowards(currentSpeed, effectiveMaxSpeed, deltaPerSecond * Time.deltaTime);
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Se o script do PlayerHealth for diferente, ajuste aqui
            // Assumindo que PlayerHealth tem TakeDamage(float)
            var playerHealth = other.gameObject.GetComponent<PlayerHealth>(); 
            
            if (playerHealth != null && stats != null)
            {
                playerHealth.TakeDamage(stats.damage);
            }
        }
    }
}