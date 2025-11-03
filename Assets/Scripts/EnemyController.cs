using UnityEngine;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    private Transform target;
    private float enemySpeed = 5f;
    private float maxSpeed = 30f;
    private float increase = 0.2f;
    [SerializeField]
    private float damage = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            // ...define o Transform daquele objeto como o nosso alvo!
            target = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            return;
        }

        transform.LookAt(target);

        if (enemySpeed < maxSpeed)
        {
            enemySpeed += increase * Time.deltaTime;
        }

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