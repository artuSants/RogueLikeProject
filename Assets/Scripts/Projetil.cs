using UnityEngine;
using System.Collections;

public class Projetil : MonoBehaviour
{
    public float speed = 50f;
    public string targetTag = "Enemy";
    public float lifeTime = 3f;
    private Coroutine lifeTimeCoroutine;
    void OnEnable()
    {
        // Inicia o timer de vida toda vez que o projétil é ativado
        lifeTimeCoroutine = StartCoroutine(ReturnToPoolAfterTime());
    }

    IEnumerator ReturnToPoolAfterTime()
    {
        // Espera pelo tempo de vida
        yield return new WaitForSeconds(lifeTime);
        
        // Devolve ao pool
        BulletPool.Instance.ReturnBullet(gameObject);
    }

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
        if (hitObject.CompareTag("Player") || hitObject.CompareTag("Bullet")) // (Crie a tag "Projectile" e coloque no prefab)
        {
            return; // Não faz nada
        }
        if (hitObject.CompareTag(targetTag))
        {
            EnemyHealth enemyHealth = hitObject.gameObject.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(StatsManager.Instance.bDamage);
            }

        }
        if (lifeTimeCoroutine != null)
        {
            StopCoroutine(lifeTimeCoroutine);
        }

        // EM VEZ DE DESTRUIR, DEVOLVE AO POOL
        BulletPool.Instance.ReturnBullet(gameObject);
    }
}