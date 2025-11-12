using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [Header("Dados")]
    public EnemyStatsSO stats; // O mesmo arquivo que está no Health

    private Transform target;
    
    // Variáveis internas para a lógica de aceleração
    private float currentSpeed; 
    private float maxSpeed = 15f; // Você pode por isso no SO se quiser também
    private float increase = 0.5f;

    private NavMeshAgent navMeshAgent;

    void Awake()
    {
        // Tenta achar player com tag, se falhar tenta achar objeto com nome "Player"
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if(p != null) target = p.transform;
        
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        if (stats != null)
        {
            // Reinicia a velocidade baseada no Stats original
            currentSpeed = stats.baseMoveSpeed;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.enabled = false;
        }
    }

    void Update()
    {
        if (target == null || navMeshAgent == null || stats == null) return;

        if (navMeshAgent.enabled)
        {
            navMeshAgent.SetDestination(target.position);
            navMeshAgent.speed = currentSpeed; // Aplica a velocidade atualizada
        }
        else
        {
            // Lógica fora do Navmesh
            transform.LookAt(target);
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
        if (currentSpeed < maxSpeed)
        {
            currentSpeed += increase * Time.deltaTime;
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