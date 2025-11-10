using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.AI;
using System.ComponentModel.Design.Serialization;

public class EnemyController : MonoBehaviour
{
    private Transform target;
    private float enemySpeed = 5f;
    private float maxSpeed = 15f;
    private float increase = 0.5f;
    private float damage = 10f;

    private NavMeshAgent navMeshAgent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    void OnEnable()
    {
        // Verifica se o NavMeshAgent está em um NavMesh válido
        if (navMeshAgent != null)
        {
            navMeshAgent.enabled = false;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (target == null || navMeshAgent == null)
        {
            return;
        }

        if (navMeshAgent.enabled)
        {
            navMeshAgent.SetDestination(target.position);
        }
        else
        {
            transform.LookAt(target);
            transform.Translate(Vector3.forward * enemySpeed * Time.deltaTime);
            if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
            {
                // **ENCONTRAMOS A NAVMESH!**
                // Agora, ativamos o agente e o "teleportamos" (Warp) 
                // para a posição válida que encontramos ('hit.position').

                navMeshAgent.enabled = true;      // Ativa o agente
                navMeshAgent.Warp(hit.position);  // Teleporta para o ponto válido
                navMeshAgent.speed = enemySpeed;  // Define a velocidade

                // A partir do próximo Update(), o 'if (navMeshAgent.enabled)'
                // será verdadeiro e o agente assumirá o controle.
            }
            if (enemySpeed < maxSpeed)
            {
                enemySpeed += increase * Time.deltaTime;
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }
}