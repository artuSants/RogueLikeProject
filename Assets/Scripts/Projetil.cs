using UnityEngine;

public class Projetil : MonoBehaviour
{
    public float speed = 50f;
    public string targetTag = "Enemy";

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        HandleHit(other.gameObject);
    }
    void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.gameObject);
    }
    void HandleHit(GameObject hitObject)
    {
        if (hitObject.CompareTag(targetTag))
        {
            EnemyHealth enemyHealth = hitObject.gameObject.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(StatsManager.Instance.bDamage);
            }
        }
        Destroy(gameObject);
    }
}