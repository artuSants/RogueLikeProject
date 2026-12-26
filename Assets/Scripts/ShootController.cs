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

    [Header("Performance")]
    [Tooltip("Intervalo (s) entre buscas de novo alvo. Buscar todo frame era desperdício: o alvo atual continua sendo validado todo frame (morte/alcance), só a BUSCA é espaçada.")]
    public float targetScanInterval = 0.15f;
    private float targetScanTimer = 0f;

    // EnemyHealth do alvo atual, cacheado na hora da troca de alvo
    // (antes era GetComponent todo frame só para checar se morreu).
    private EnemyHealth nearestEnemyHealth;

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
            if (nearestEnemyHealth != null && nearestEnemyHealth.isDead)
            {
                nearestEnemy = null;
                nearestEnemyHealth = null;
            }
            else
            {
                float distToCurrent = Vector3.Distance(transform.position, nearestEnemy.transform.position);
                float loseRange = StatsManager.Instance.atkRange + 1.0f;

                if (!nearestEnemy.activeInHierarchy || distToCurrent > loseRange)
                {
                    nearestEnemy = null; // Perde o alvo
                    nearestEnemyHealth = null;
                }
            }
        }

        // --- ENCONTRAR NOVO ALVO (COM THROTTLE) ---
        // A busca completa só roda a cada targetScanInterval segundos,
        // ou imediatamente quando estamos sem alvo.
        targetScanTimer -= Time.deltaTime;
        if (targetScanTimer <= 0f || nearestEnemy == null)
        {
            targetScanTimer = targetScanInterval;
            UpdateNearestEnemy();
        }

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
        // Consulta a lista de inimigos em campo mantida pelo EnemyPool.
        // Antes: FindGameObjectsWithTag("Enemy") + GetComponent por inimigo,
        // a cada frame — alocava um array novo e varria a cena inteira.
        if (EnemyPool.Instance == null) return;
        var active = EnemyPool.Instance.ActiveEnemies;

        Vector3 myPos = transform.position;
        float nearestSqr = Mathf.Infinity;
        EnemyHealth tempNearest = null;

        for (int i = 0; i < active.Count; i++)
        {
            EnemyHealth health = active[i];

            // Ignora morto ou devolvido ao pool
            if (health == null || health.isDead || !health.gameObject.activeInHierarchy)
            {
                continue;
            }

            // sqrMagnitude evita a raiz quadrada do Vector3.Distance por inimigo
            float sqr = (health.transform.position - myPos).sqrMagnitude;

            if (sqr < nearestSqr)
            {
                nearestSqr = sqr;
                tempNearest = health;
            }
        }

        float atkRange = StatsManager.Instance.atkRange;

        // Range and aim-lock logic
        if (tempNearest != null && nearestSqr <= atkRange * atkRange)
        {
            if (nearestEnemy == null)
            {
                nearestEnemy = tempNearest.gameObject;
                nearestEnemyHealth = tempNearest;
                aimLockTimer = aimLockDuration;
            }
            else if (nearestEnemyHealth != tempNearest)
            {
                // apply hysteresis: only switch if the new target is significantly closer
                float currentDistance = Vector3.Distance(myPos, nearestEnemy.transform.position);
                float nearestDistance = Mathf.Sqrt(nearestSqr);
                if (aimLockTimer <= 0f && nearestDistance < currentDistance - aimHysteresis)
                {
                    nearestEnemy = tempNearest.gameObject;
                    nearestEnemyHealth = tempNearest;
                    aimLockTimer = aimLockDuration;
                }
                // else keep current target until lock expires or candidate is clearly better
            }
            // else same target -> nothing to do
        }
        else
        {
            nearestEnemy = null;
            nearestEnemyHealth = null;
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