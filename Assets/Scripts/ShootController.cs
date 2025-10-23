using UnityEngine;

public class ShootController : MonoBehaviour
{
    [Header("Referências")]
    public GameObject bulletPrefab;
    public Transform mira; // Ponto de disparo da bala

    [Header("Configurações de Tiro")]
    [Tooltip("Quantos tiros por segundo.")]
    public float fireRate = 2f; // 2 tiros por segundo
    public float shotForce = 50f;

    [Header("Configurações da Mira")]
    [Tooltip("Com que frequência (em segundos) o script procura um novo alvo.")]
    public float targetSearchInterval = 1f; // Procura um novo alvo a cada 1 segundo

    
    
    // Variáveis privadas
    private GameObject nearestEnemy = null;
    private float nextFireTime = 0f;
    private float searchCountdown;

    void Start()
    {
        // Começa o countdown para a primeira busca
        searchCountdown = 0f;
    }

    void Update()
    {
        // --- 1. Lógica de Busca de Alvo (Otimizada) ---
        searchCountdown -= Time.deltaTime;
        if (searchCountdown <= 0f)
        {
            // Reseta o contador e procura o alvo
            searchCountdown = targetSearchInterval;
            UpdateNearestEnemy();
        }

        // --- 2. Lógica de Mira e Disparo ---
        if (nearestEnemy != null)
        {
            // Mira no inimigo
            // (Esta lógica de mira pode precisar de ajustes dependendo do seu jogo 3D/Isométrico)
            Vector3 lookDirection = nearestEnemy.transform.position - transform.position;
            lookDirection.y = 0; // Mantém o jogador reto (se for um jogo no plano XZ)
            transform.rotation = Quaternion.LookRotation(lookDirection);

            // Atira (se o tempo de recarga já passou)
            if (Time.time > nextFireTime)
            {
                Disparar();
                // Define o tempo do próximo tiro
                nextFireTime = Time.time + (1f / fireRate);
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

        // Define o alvo principal
        nearestEnemy = tempNearest;
    }

    void Disparar()
    {
        // (Assumindo que o alvo está na mira, podemos atirar reto)
        Vector3 direction = (nearestEnemy.transform.position - mira.position).normalized;

        GameObject projetil = Instantiate(bulletPrefab, mira.position, Quaternion.LookRotation(direction));

        Rigidbody rb = projetil.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(direction * shotForce, ForceMode.Impulse);
        }
        Destroy(projetil, 3f); // Destrói a bala depois de 3 segundos
    }
}