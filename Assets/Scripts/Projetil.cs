using UnityEngine;
using System.Collections;

public class Projetil : MonoBehaviour
{
    public float speed = 50f;
    public string targetTag = "Enemy";
    public float lifeTime = 3f;
    private Coroutine lifeTimeCoroutine;
    private Vector3 moveDirection = Vector3.forward;
    
    // Allow ShootController to set a fixed world-space direction so the projectile
    // keeps going straight regardless of later rotations of the player.
    public void SetDirection(Vector3 worldDirection)
    {
        moveDirection = worldDirection.normalized;
        // Align rotation to direction for consistent visuals
        if (moveDirection.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(moveDirection);
    }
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
        // Move using a fixed world-space direction to avoid re-orientation after spawn
        transform.position += moveDirection * speed * Time.deltaTime;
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