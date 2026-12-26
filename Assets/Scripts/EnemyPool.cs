using UnityEngine;
using System.Collections.Generic; // Necessário para Dicionários e Filas!

public class EnemyPool : MonoBehaviour
{
    // Singleton para acesso global
    public static EnemyPool Instance;

    [Header("Configuração dos Inimigos")]
    [Tooltip("Arraste TODOS os seus prefabs de inimigos para esta lista.")]
    public List<GameObject> enemyPrefabs;

    // Um Dicionário que guarda uma "fila" (Queue) diferente para cada tipo de inimigo
    private Dictionary<string, Queue<GameObject>> pools = new Dictionary<string, Queue<GameObject>>();
    
    // Onde os inimigos serão guardados na Hierarquia
    private Transform enemyContainer;

    // Inimigos atualmente fora do pool (em campo). A mira (ShootController)
    // consulta esta lista em vez de usar FindGameObjectsWithTag a cada busca,
    // que era o principal gargalo com muitos inimigos na tela.
    // O EnemyHealth de cada inimigo fica cacheado junto para evitar GetComponent.
    public readonly List<EnemyHealth> ActiveEnemies = new List<EnemyHealth>();

    private void RegisterActive(GameObject enemy)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null && !ActiveEnemies.Contains(health))
        {
            ActiveEnemies.Add(health);
        }
    }

    private void UnregisterActive(GameObject enemy)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
        {
            ActiveEnemies.Remove(health);
        }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. Encontra ou cria o container
        GameObject containerObj = GameObject.Find("[EnemyContainer]");
        if (containerObj == null)
        {
            containerObj = new GameObject("[EnemyContainer]");
        }
        enemyContainer = containerObj.transform;

        // 2. Cria as "piscinas" (uma para cada prefab)
        foreach (GameObject prefab in enemyPrefabs)
        {
            // Usa o NOME do prefab como a "chave" (Key)
            pools.Add(prefab.name, new Queue<GameObject>());
        }
    }

    /// <summary>
    /// Pede um inimigo de um tipo específico (prefab) ao pool.
    /// </summary>
    public GameObject GetEnemy(GameObject prefab)
    {
        string key = prefab.name; // A "chave" é o nome do prefab

        // Se a piscina não existe (segurança), cria uma
        if (!pools.ContainsKey(key))
        {
            pools.Add(key, new Queue<GameObject>());
        }

        // Se a piscina TEM um inimigo inativo, reutiliza-o
        if (pools[key].Count > 0)
        {
            GameObject enemy = pools[key].Dequeue(); // Tira da fila

            RegisterActive(enemy);
            return enemy;
        }
        else
        {
            // Se a piscina ESTÁ VAZIA, cria um novo (é o "custo" de expandir o pool)
            GameObject enemy = Instantiate(prefab, enemyContainer);
            enemy.name = key; // IMPORTANTE: Define o nome da instância!

            enemy.SetActive(false);
            RegisterActive(enemy);
            return enemy;
        }
    }

    /// <summary>
    /// Devolve um inimigo inativo ao pool.
    /// </summary>
    public void ReturnEnemy(GameObject enemy)
    {
        string key = enemy.name; // O nome da instância é a "chave"

        if (pools.ContainsKey(key))
        {
            UnregisterActive(enemy);
            enemy.SetActive(false); // Desativa-o
            pools[key].Enqueue(enemy); // Põe-no de volta na fila
        }
        else
        {
            // Failsafe: se for um inimigo que não pertence ao pool
            Debug.LogWarning("Este inimigo não pertence a um pool: " + key);
            Destroy(enemy);
        }
    }
}