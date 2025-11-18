using UnityEngine;
using System.Collections.Generic; // Necessário para a Fila (Queue)

public class BulletPool : MonoBehaviour
{
    // Singleton para acesso fácil
    public static BulletPool Instance;

    [Header("Configuração do Pool")]
    public GameObject bulletPrefab;
    [Tooltip("Quantos projéteis criar no início (para evitar 'lag' no primeiro tiro).")]
    public int initialPoolSize = 100;
    [Tooltip("Tamanho máximo do pool (evita crescimento indefinido). Set to 0 for unlimited.")]
    public int maxPoolSize = 500;

    // A "piscina" que guarda os projéteis inativos
    private Queue<GameObject> pool = new Queue<GameObject>();

    // Estatísticas de pool dinâmico
    private int totalCreated = 0; // quantos objetos de bala já foram instanciados
    private int activeCount = 0;  // quantos estão ativos no momento
    private int peakActive = 0;   // pico de uso observado

    // O container para manter a Hierarquia limpa
    private Transform bulletContainer;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Encontra ou cria o container
        GameObject containerObj = GameObject.Find("[BulletContainer]");
        if (containerObj == null)
        {
            containerObj = new GameObject("[BulletContainer]");
        }
        bulletContainer = containerObj.transform;

        // "Pré-aquece" o pool: cria os projéteis iniciais
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, bulletContainer);
            bullet.SetActive(false); // Começa desativado
            pool.Enqueue(bullet); // Adiciona na fila
            totalCreated++;
        }

        // Sanity: if initialPoolSize is zero, ensure at least one created
        if (totalCreated == 0 && bulletPrefab != null)
        {
            GameObject b = Instantiate(bulletPrefab, bulletContainer);
            b.SetActive(false);
            pool.Enqueue(b);
            totalCreated = 1;
        }
    }

    /// <summary>
    /// Pega um projétil do pool.
    /// </summary>
    public GameObject GetBullet()
    {
        // If pool has available bullets, reuse one
        if (pool.Count > 0)
        {
            GameObject bullet = pool.Dequeue();
            // Reset common state before activating to avoid visual glitches
            bullet.transform.SetParent(bulletContainer);
            bullet.transform.localRotation = Quaternion.identity;
            bullet.transform.localPosition = Vector3.zero; // container-local reset is safe
            var rb = bullet.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.rotation = Quaternion.identity;
                rb.Sleep();
            }
            bullet.SetActive(true); // Ativa!

            activeCount++;
            peakActive = Mathf.Max(peakActive, activeCount);
            return bullet;
        }

        // Pool empty -> expand dynamically when possible
        int expandBy = Mathf.Max(1, Mathf.FloorToInt(totalCreated * 0.5f)); // grow by 50% of created
        if (totalCreated == 0) expandBy = Mathf.Max(1, initialPoolSize);

        // Respect maxPoolSize if specified (>0)
        if (maxPoolSize > 0)
        {
            int availableRoom = Mathf.Max(0, maxPoolSize - totalCreated);
            expandBy = Mathf.Min(expandBy, Mathf.Max(1, availableRoom));
        }

        // If there's no room to expand (max reached), just instantiate one temporary
        if (expandBy <= 0)
        {
            Debug.LogWarning("BulletPool reached maxPoolSize; instantiating a temporary bullet.");
            GameObject tmp = Instantiate(bulletPrefab, bulletContainer);
            totalCreated++;
            activeCount++;
            peakActive = Mathf.Max(peakActive, activeCount);
            return tmp;
        }

        // Create new bullets and enqueue them (except we'll immediately use one)
        for (int i = 0; i < expandBy; i++)
        {
            GameObject b = Instantiate(bulletPrefab, bulletContainer);
            b.SetActive(false);
            pool.Enqueue(b);
            totalCreated++;
        }

        Debug.Log($"BulletPool: expanded pool by {expandBy}. totalCreated={totalCreated} poolCount={pool.Count}");

        // Now dequeue one and return
        GameObject bullet2 = pool.Dequeue();
        bullet2.transform.SetParent(bulletContainer);
        bullet2.transform.localRotation = Quaternion.identity;
        bullet2.transform.localPosition = Vector3.zero;
        var rb2 = bullet2.GetComponent<Rigidbody>();
        if (rb2 != null)
        {
            rb2.linearVelocity = Vector3.zero;
            rb2.angularVelocity = Vector3.zero;
            rb2.rotation = Quaternion.identity;
            rb2.Sleep();
        }
        bullet2.SetActive(true);

        activeCount++;
        peakActive = Mathf.Max(peakActive, activeCount);
        return bullet2;
    }

    /// <summary>
    /// Devolve um projétil ao pool.
    /// </summary>
    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false); // Desativa
        // Parent back to container to keep hierarchy tidy
        bullet.transform.SetParent(bulletContainer);
        pool.Enqueue(bullet); // Coloca de volta na fila

        activeCount = Mathf.Max(0, activeCount - 1);
    }
}