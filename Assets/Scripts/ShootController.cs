using UnityEngine;

public class ShootController : MonoBehaviour
{
    [Header("Referências")]
    public GameObject bulletPrefab;
    public Transform mira; // Ponto de disparo da bala
    public Transform bulletContainer;

    [Header("Configurações de Tiro")]
    [Tooltip("Quantos tiros por segundo.")]
    private float cooldown;

    [Header("Configurações da Mira")]
    public GameObject nearestEnemy = null;

    private CharacterAnimation characterAnimation;
    private bool isAiming = false;

    void Start()
    {
        characterAnimation = GetComponent<CharacterAnimation>();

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
        if (cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }

        // --- 1. LÓGICA DE ALVO (VALIDAR ALVO ATUAL) ---
        if (nearestEnemy != null)
        {
            float distToCurrent = Vector3.Distance(transform.position, nearestEnemy.transform.position);
            float loseRange = StatsManager.Instance.atkRange + 1.0f; 

            if (!nearestEnemy.activeInHierarchy || distToCurrent > loseRange) 
            {
                nearestEnemy = null; // Perde o alvo
            }
        }

        // --- ENCONTRAR NOVO ALVO ---
        if (nearestEnemy == null)
        {
            UpdateNearestEnemy(); 
        }

        // --- LÓGICA DE ANIMAÇÃO (LIGAR/DESLIGAR MIRA) ---
        if (nearestEnemy != null && !isAiming)
        {
            characterAnimation.SetAiming(true);
            isAiming = true;
        }
        else if (nearestEnemy == null && isAiming)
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

        // Range
        if (tempNearest != null && nearestDistance <= StatsManager.Instance.atkRange)
        {
            nearestEnemy = tempNearest;
        }
        else
        {
            nearestEnemy = null;
        }
    }

    void Disparar()
    {
        int amount = StatsManager.Instance.bulletAmount;
        float spacing = StatsManager.Instance.angleSpacing;

        Vector3 spawnPosition = mira.position;
        Quaternion baseRotation = mira.rotation;


        if (amount == 1)
        {
            // 1. PEDE um projétil ao pool
            GameObject bullet = BulletPool.Instance.GetBullet();
            if (bullet == null) return; // Segurança

            // 2. POSICIONA o projétil
            bullet.transform.position = spawnPosition;
            bullet.transform.rotation = baseRotation;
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
            }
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