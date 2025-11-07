using UnityEngine;

public class ShootController : MonoBehaviour
{
    [Header("Referências")]
    public GameObject bulletPrefab;
    public Transform mira; // Ponto de disparo da bala

    [Header("Configurações de Tiro")]
    [Tooltip("Quantos tiros por segundo.")]
    private float shotInterval;
    private float cooldown;

    [Header("Configurações da Mira")]
    public GameObject nearestEnemy = null; 
    void Start()
    {
        shotInterval = 1f / StatsManager.Instance.fireRate;
    }

    void Update()
    {
        if(cooldown > 0f)
        {
            cooldown -= Time.deltaTime;
        }
        UpdateNearestEnemy();

        // --- 2. Lógica de Mira e Disparo ---
        if (nearestEnemy != null)
        {
            // Mira no inimigo
            // (Esta lógica de mira pode precisar de ajustes dependendo do seu jogo 3D/Isométrico)
            Vector3 lookDirection = nearestEnemy.transform.position - transform.position;
            lookDirection.y = 0; // Mantém o jogador reto (se for um jogo no plano XZ)
            transform.rotation = Quaternion.LookRotation(lookDirection);

            // Atira (se o tempo de recarga já passou)
            if (cooldown <= 0f)
            {
                Disparar();
                // Define o tempo do próximo tiro
                cooldown = shotInterval;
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
        if(tempNearest != null && nearestDistance <= StatsManager.Instance.atkRange)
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
        GameObject bullet = Instantiate(bulletPrefab, mira.position, mira.rotation);
        Destroy(bullet, 5f);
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