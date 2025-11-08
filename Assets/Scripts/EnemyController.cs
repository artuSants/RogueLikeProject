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
    private bool isOnNavMesh;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    void OnEnable()
    {
        // Verifica se o NavMeshAgent está em um NavMesh válido
        isOnNavMesh = false;
        if(navMeshAgent != null)
        {
            navMeshAgent.speed = enemySpeed;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (target == null || navMeshAgent == null)
        {
            return;
        }

        if (!isOnNavMesh && navMeshAgent.isOnNavMesh)
        {
            isOnNavMesh = true;
        }
        if (isOnNavMesh)
        {
            navMeshAgent.SetDestination(target.position);
        }
        else
        {
            if (enemySpeed < maxSpeed)
            {
                enemySpeed += increase * Time.deltaTime;
            }
        }
        transform.LookAt(target);
            transform.Translate(Vector3.forward * enemySpeed * Time.deltaTime);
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