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
    public float turnSpeed = 10f; // Velocidade de rotação da mira
    void Start()
    {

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
        UpdateNearestEnemy();

        // --- 2. Lógica de Mira e Disparo ---
        if (nearestEnemy != null)
        {
            if (nearestEnemy.activeInHierarchy == false)
            {
                nearestEnemy = null; // Perde o alvo

            }
            else
            {
                // Verifica se o alvo atual saiu do alcance
                float distToCurrent = Vector3.Distance(transform.position, nearestEnemy.transform.position);
                if (distToCurrent > StatsManager.Instance.atkRange)
                {
                    nearestEnemy = null; // Perde o alvo
                }
            }

        }
        if (nearestEnemy == null)
        {
            UpdateNearestEnemy(); // Esta função já checa o alcance
        }
        
        if (nearestEnemy != null)
        {
            // --- 3. CORREÇÃO DE ROTAÇÃO (SEM VIBRAÇÃO) ---
            // Em vez de "teleportar" a rotação, vamos girar suavemente.
            Vector3 lookDirection = nearestEnemy.transform.position - transform.position;
            lookDirection.y = 0;

            // Calcula a rotação que "queremos" ter
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

            // Usa Slerp para mover suavemente da rotação ATUAL para a rotação ALVO
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSpeed);
            // --- FIM DA CORREÇÃO DE ROTAÇÃO ---


            // Atira (se o tempo de recarga já passou)
            if (cooldown <= 0f)
            {
                Disparar();

                // --- 4. CORREÇÃO DO 'fireRate' ---
                // Calcula o cooldown usando o valor ATUAL do StatsManager,
                // em vez de usar o 'shotInterval' antigo do Start().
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


        StatsManager stats = GetComponent<StatsManager>();


        if (stats != null)
        {

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, stats.atkRange);
        }
    }
}