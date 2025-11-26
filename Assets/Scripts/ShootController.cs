using UnityEngine;
using System.Collections;

public class ShootController : MonoBehaviour
{
    [Header("Referências")]
    public GameObject bulletPrefab;
    public Transform mira; // Ponto de disparo da bala
    public Transform bulletContainer;

    [Header("Sons")]
    public AudioSource audioSource; // Arraste o AudioSource aqui
    public AudioClip shootSound;

    [Header("Efeitos Visuais")]
    public GameObject muzzleFlashObject; // Arraste o objeto da luz/explosão aqui
    public float flashDuration = 0.05f;  // Tempo que a luz fica acesa (bem rápido)

    [Header("Configurações de Tiro")]
    [Tooltip("Quantos tiros por segundo.")]
    private float cooldown;

    [Header("Configurações da Mira")]
    public GameObject nearestEnemy = null;

    private CharacterAnimation characterAnimation;
    private bool isAiming = false;
    private PlayerHealth playerHealth;
    [Header("Aim")]
    [Tooltip("Seconds to keep the current aim before allowing a target switch (helps stabilize shots at high fire rate)")]
    public float aimLockDuration = 0.25f;
    private float aimLockTimer = 0f;
    [Tooltip("Meters of distance hysteresis required before switching target. New target must be this much closer to replace current.")]
    public float aimHysteresis = 0.5f;

    void Start()
    {
        characterAnimation = GetComponent<CharacterAnimation>();
        playerHealth = GetComponent<PlayerHealth>();

        if (bulletContainer == null)
        {
            GameObject containerObj = GameObject.Find("[BulletContainer]");
            if (containerObj == null)
            {
                containerObj = new GameObject("[BulletContainer]");
            }
            bulletContainer = containerObj.transform;
        }
    }

    void Update()
    {
        // If player is dead, stop all aiming/shooting logic
        if (playerHealth != null && playerHealth.isDead)
        {
            if (isAiming)
            {
                characterAnimation.SetAiming(false);
                isAiming = false;
            }
            return;
        }

        // decrement aimLockTimer
        if (aimLockTimer > 0f) aimLockTimer -= Time.deltaTime;
        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }

        // --- 1. LÓGICA DE ALVO (VALIDAR ALVO ATUAL) ---
        if (nearestEnemy != null)
        {
            // If the target died, immediately lose the target so we stop aiming
            EnemyHealth curHealth = nearestEnemy.GetComponent<EnemyHealth>();
            if (curHealth != null && curHealth.isDead)
            {
                nearestEnemy = null;
            }
            else
            {
                float distToCurrent = Vector3.Distance(transform.position, nearestEnemy.transform.position);
                float loseRange = StatsManager.Instance.atkRange + 1.0f; 

                if (!nearestEnemy.activeInHierarchy || distToCurrent > loseRange) 
                {
                    nearestEnemy = null; // Perde o alvo
                }
            }
        }
        
        // --- ENCONTRAR NOVO ALVO ---
        UpdateNearestEnemy();

        // --- LÓGICA DE ANIMAÇÃO (LIGAR/DESLIGAR MIRA) ---
        // Only show the aiming pose when the target is actually inside the attack range.
        bool inAttackRange = false;
        if (nearestEnemy != null)
        {
            float distToTarget = Vector3.Distance(transform.position, nearestEnemy.transform.position);
            inAttackRange = (distToTarget <= StatsManager.Instance.atkRange);
        }

        if (inAttackRange && !isAiming)
        {
            characterAnimation.SetAiming(true);
            isAiming = true;
        }
        else if (!inAttackRange && isAiming)
        {
            characterAnimation.SetAiming(false);
            isAiming = false;
        }

        // --- 2. LÓGICA DE TIRO E VELOCIDADE DE ANIMAÇÃO ---
        if (nearestEnemy != null)
        {
            // Pega a cadência atual
            float currentFireRate = StatsManager.Instance.fireRate;

            // NOVO: Envia a cadência para o Animator CADA FRAME
            // (Se o jogador pegar um upgrade, a animação acelera em tempo real)
            characterAnimation.UpdateFireRate(currentFireRate);

            // Mira
            Vector3 lookDirection = nearestEnemy.transform.position - transform.position;
            lookDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = targetRotation;

            // Atira
            if (cooldown <= 0f)
            {
                Disparar();
                // Usamos a variável local para garantir a sincronia
                cooldown = 1f / currentFireRate; 
            }
        }
        else
        {
            // NOVO: Se não estamos mirando, resetamos a velocidade da animação
            // para o padrão (1), caso contrário ela ficaria "presa" na
            // velocidade do último tiro.
            characterAnimation.UpdateFireRate(1f);
        }
    }// Esta é a função que você começou a escrever, mas otimizada
    void UpdateNearestEnemy()
    {
        GameObject[] allObj = GameObject.FindGameObjectsWithTag("Enemy");

        float nearestDistance = Mathf.Infinity;
        GameObject tempNearest = null;

        foreach (GameObject enemy in allObj)
        {
            // --- ADICIONAMOS ESTA CHECAGEM ---
            // Tenta pegar o script de vida do inimigo
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            
            // Se o inimigo não tiver vida, ou JÁ ESTIVER MORTO, pule para o próximo
            if (health == null || health.isDead)
            {
                continue; // Ignora este inimigo
            }
            // ------------------------------------

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                tempNearest = enemy;
            }
        }

        // Range and aim-lock logic
        if (tempNearest != null && nearestDistance <= StatsManager.Instance.atkRange)
        {
            if (nearestEnemy == null)
            {
                nearestEnemy = tempNearest;
                aimLockTimer = aimLockDuration;
            }
            else if (nearestEnemy != tempNearest)
            {
                // apply hysteresis: only switch if the new target is significantly closer
                float currentDistance = Vector3.Distance(transform.position, nearestEnemy.transform.position);
                if (aimLockTimer <= 0f && nearestDistance < currentDistance - aimHysteresis)
                {
                    nearestEnemy = tempNearest;
                    aimLockTimer = aimLockDuration;
                }
                // else keep current target until lock expires or candidate is clearly better
            }
            // else same target -> nothing to do
        }
        else
        {
            nearestEnemy = null;
            aimLockTimer = 0f;
        }
    }

    void Disparar()
    {
        int amount = StatsManager.Instance.bulletAmount;
        float spacing = StatsManager.Instance.angleSpacing;

        Vector3 spawnPosition = mira.position;
        Quaternion baseRotation = mira.rotation;

        if (audioSource != null && shootSound != null)
        {
            // PlayOneShot permite vários sons de tiro rápidos sem cortar
            audioSource.PlayOneShot(shootSound); 
        }

        if (amount == 1)
        {
            // 1. PEDE um projétil ao pool
            GameObject bullet = BulletPool.Instance.GetBullet();
            if (bullet == null) return; // Segurança

            // 2. POSICIONA o projétil
            bullet.transform.position = spawnPosition;
            bullet.transform.rotation = baseRotation;
            // Ensure projectile keeps moving in this world-space direction
            var proj = bullet.GetComponent<Projetil>();
            if (proj != null) proj.SetDirection(bullet.transform.forward);
            // O 'bullet.SetActive(true)' já foi feito pelo pool
        }
        else
        {
            float startAngle = -((float)amount - 1) / 2f * spacing;

            for (int i = 0; i < amount; i++)
            {
                float currentAngle = startAngle + (i * spacing);
                Quaternion angleOffset = Quaternion.Euler(0, currentAngle, 0);
                Quaternion finalRotation = baseRotation * angleOffset;

                // 1. PEDE um projétil ao pool
                GameObject bullet = BulletPool.Instance.GetBullet();
                if (bullet == null) continue; // Pula este se o pool falhar

                // 2. POSICIONA o projétil
                bullet.transform.position = spawnPosition;
                bullet.transform.rotation = finalRotation;
                var proj2 = bullet.GetComponent<Projetil>();
                if (proj2 != null) proj2.SetDirection(bullet.transform.forward);
            }
        }
        StartCoroutine(MuzzleFlashRoutine());
    }
    IEnumerator MuzzleFlashRoutine()
    {
        if (muzzleFlashObject != null)
        {
            // 1. Liga o flash
            muzzleFlashObject.SetActive(true);

            // (Opcional) Gira aleatoriamente para não parecer estático
            muzzleFlashObject.transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));

            // 2. Espera uma fração de segundo
            yield return new WaitForSeconds(flashDuration);

            // 3. Desliga o flash
            muzzleFlashObject.SetActive(false);
        }
    }
    void OnDrawGizmosSelected()
    {


        if (Application.isPlaying && StatsManager.Instance != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, StatsManager.Instance.atkRange);
        }
    }
}