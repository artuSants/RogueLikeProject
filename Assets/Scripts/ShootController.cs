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

        // --- 1. LÓGICA DE ALVO ---
        // Primeiro, valida o alvo ATUAL
        if (nearestEnemy != null)
        {
            // O alvo morreu ou saiu do alcance?
            float distToCurrent = Vector3.Distance(transform.position, nearestEnemy.transform.position);
            
            // Note a verificação '!nearestEnemy.activeInHierarchy'
            if (!nearestEnemy.activeInHierarchy || distToCurrent > StatsManager.Instance.atkRange)
            {
                nearestEnemy = null; // Perde o alvo
            }
        }

        // Se não temos um alvo (ou perdemos o anterior), TENTE encontrar um novo.
        if (nearestEnemy == null)
        {
            // Só chama a função cara UMA VEZ e SÓ QUANDO PRECISO
            UpdateNearestEnemy(); 
        }
        if (nearestEnemy != null && !isAiming)
        {
            // Acabamos de ADQUIRIR um alvo
            characterAnimation.SetAiming(true);
            isAiming = true;
        }
        else if (nearestEnemy == null && isAiming)
        {
            // Acabamos de PERDER o alvo
            characterAnimation.SetAiming(false);
            isAiming = false;
        }

        // --- 2. LÓGICA DE TIRO ---
        // Se, depois de tudo, temos um alvo válido...
        if (nearestEnemy != null)
        {
            // Mira
            Vector3 lookDirection = nearestEnemy.transform.position - transform.position;
            lookDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = targetRotation;

            // Atira
            if (cooldown <= 0f)
            {
                Disparar();
                cooldown = 1f / StatsManager.Instance.fireRate;
            }
        }
    }
    // Esta é a função que você começou a escrever, mas otimizada
    void UpdateNearestEnemy()
    {
        // A função LENTA que agora só roda de vez em quando
        GameObject[] allObj = GameObject.FindGameObjectsWithTag("Enemy");

        float nearestDistance = Mathf.Infinity; // Começa com uma distância "infinita"
        GameObject tempNearest = null;

        // Loop para encontrar o mais próximo
        foreach (GameObject enemy in allObj)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                // Se este inimigo for mais próximo, salva ele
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