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

    // A "piscina" que guarda os projéteis inativos
    private Queue<GameObject> pool = new Queue<GameObject>();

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
        }
    }

    /// <summary>
    /// Pega um projétil do pool.
    /// </summary>
    public GameObject GetBullet()
    {
        if (pool.Count > 0)
        {
            // Pega um projétil da fila
            GameObject bullet = pool.Dequeue();
            // Reset common state before activating to avoid visual glitches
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
            return bullet;
        }
        else
        {
            // O pool está vazio (o fire rate está muito alto!)
            // Cria um novo (lento), mas evita crashar.
            Debug.LogWarning("O Pool de Projéteis está vazio! Aumente o initialPoolSize.");
            GameObject bullet = Instantiate(bulletPrefab, bulletContainer);
            return bullet;
        }
    }

    /// <summary>
    /// Devolve um projétil ao pool.
    /// </summary>
    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false); // Desativa
        pool.Enqueue(bullet); // Coloca de volta na fila
    }
}