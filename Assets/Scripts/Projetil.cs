using UnityEngine;
using System.Collections;

public class Projetil : MonoBehaviour
{
    public float speed = 50f;
    public string targetTag = "Enemy";
    public float lifeTime = 3f;
    private Coroutine lifeTimeCoroutine;
    private Vector3 moveDirection = Vector3.forward;
    // TRAVA DE SEGURANÇA: Impede que a bala tente voltar 2x pro pool no mesmo frame
    private bool isReturningToPool = false;
    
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
        isReturningToPool = false;
        // Inicia o timer de vida toda vez que o projétil é ativado
        lifeTimeCoroutine = StartCoroutine(ReturnToPoolAfterTime());
    }

    IEnumerator ReturnToPoolAfterTime()
    {
        // Espera pelo tempo de vida
        yield return new WaitForSeconds(lifeTime);
        
        // Devolve ao pool
        ReturnToPool();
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
        if (isReturningToPool) return;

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
        ReturnToPool();
    }

    void ReturnToPool()
    {
        if (isReturningToPool) return; // Segurança extra
        isReturningToPool = true; // Ativa a trava

        if (lifeTimeCoroutine != null)
        {
            StopCoroutine(lifeTimeCoroutine);
        }

        BulletPool.Instance.ReturnBullet(gameObject);
    }
}