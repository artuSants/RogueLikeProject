using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class DynamicChunkLoader : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    
    [Header("Chunks Comuns (Floresta, Deserto, etc)")]
    public List<GameObject> normalPrefabs;

    [Header("Chunks Especiais (Vilas, Boss, etc)")]
    public List<GameObject> specialPrefabs; // Coloque o Chunk 6 aqui!

    [Header("Configurações do Mundo")]
    public float chunkSize = 50f;
    public int loadRadius = 2;
    public float loadWait = 1f;

    [Header("Regras de Spawn Especial")]
    [Tooltip("Quantos 'chunks' de distância o jogador precisa andar para poder aparecer outro especial.")]
    public float minChunkDistanceForSpecial = 3f; // Ex: 3 blocos de distância
    [Tooltip("Chance (0 a 100) de um especial aparecer se a distância for atingida.")]
    [Range(0, 100)] public int specialSpawnChance = 100; 

    // --- Variáveis Privadas ---
    private Transform chunkContainer;
    private Vector2Int currentPlayerChunk;
    private Dictionary<Vector2Int, GameObject> activeChunks = new Dictionary<Vector2Int, GameObject>();
    
    // Multi-Pool: Separa comuns e especiais para não misturar
    private Dictionary<string, Queue<GameObject>> chunkPools = new Dictionary<string, Queue<GameObject>>();

    private NavMeshSurface navMeshSurface;
    private bool isUpdatingWorld = false; // Trava para não rodar rotinas encavaladas
    
    // Guarda a coordenada do ÚLTIMO especial que spawnou
    // Iniciamos longe o suficiente (negativo) para permitir o primeiro spawn logo de cara
    private Vector2Int lastSpecialChunkCoord = new Vector2Int(-999, -999);

    void Start()
    {
        navMeshSurface = GetComponent<NavMeshSurface>();
        chunkContainer = new GameObject("[ChunkContainer]").transform;
        
        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player == null)
        {
            this.enabled = false; 
            return;
        }

        // Carregamento inicial imediato (sem delay para não cair no void)
        currentPlayerChunk = GetChunkCoordsFromPosition(player.position);
        StartCoroutine(UpdateChunksRoutine(true)); 
    }

    void Update()
    {
        if (player == null || isUpdatingWorld) return;

        Vector2Int newPlayerChunk = GetChunkCoordsFromPosition(player.position);
        
        // Se mudou de chunk, inicia a rotina de atualização
        if (newPlayerChunk != currentPlayerChunk)
        {
            currentPlayerChunk = newPlayerChunk;
            StartCoroutine(UpdateChunksRoutine(false));
        }
    }

    Vector2Int GetChunkCoordsFromPosition(Vector3 pos)
    {
        int x = Mathf.RoundToInt(pos.x / chunkSize);
        int z = Mathf.RoundToInt(pos.z / chunkSize);
        return new Vector2Int(x, z);
    }

    // --- ROTINA PRINCIPAL (OTIMIZADA) ---
    IEnumerator UpdateChunksRoutine(bool isInstant)
    {
        isUpdatingWorld = true;

        // 1. DESATIVAÇÃO (Rápido, pode fazer tudo num frame)
        List<Vector2Int> chunksToDisable = new List<Vector2Int>();
        foreach (var kvp in activeChunks)
        {
            if (GetDistance(kvp.Key, currentPlayerChunk) > loadRadius)
            {
                chunksToDisable.Add(kvp.Key);
            }
        }
        
        foreach (Vector2Int key in chunksToDisable)
        {
            RecycleChunk(key);
        }

        // 2. ATIVAÇÃO (Lento? Fazemos um por frame!)
        bool spawnedSomethingNew = false;

        for (int x = -loadRadius; x <= loadRadius; x++)
        {
            for (int z = -loadRadius; z <= loadRadius; z++)
            {
                Vector2Int targetKey = new Vector2Int(currentPlayerChunk.x + x, currentPlayerChunk.y + z);

                if (!activeChunks.ContainsKey(targetKey))
                {
                    // Cria/Ativa o chunk
                    SpawnChunkAt(targetKey);
                    spawnedSomethingNew = true;

                    // OTIMIZAÇÃO CRUCIAL:
                    // Se não for o load inicial, espera um frame entre cada spawn.
                    // Isso elimina o travamento (stutter).
                    if (!isInstant) yield return null; 
                }
            }
        }

        // 3. REBAKE NAVMESH (Só se algo mudou)
        if (spawnedSomethingNew && navMeshSurface != null)
        {
            // Espera mais um frame para garantir que tudo se posicionou
            yield return new WaitForSeconds(loadWait); 
            
            NavMeshData navData = navMeshSurface.navMeshData;
            AsyncOperation op = navMeshSurface.UpdateNavMesh(navData);
            while (!op.isDone) yield return null;
        }

        isUpdatingWorld = false;
    }

    // --- LÓGICA DE SPAWN INTELIGENTE ---
    void SpawnChunkAt(Vector2Int key)
    {
        GameObject prefabToUse = null;

        // 1. Calcula distância até o último especial
        float distToLastSpecial = Vector2.Distance(key, lastSpecialChunkCoord);

        // 2. Decide se vai ser Especial ou Comum
        bool canSpawnSpecial = (specialPrefabs.Count > 0) && 
                               (distToLastSpecial >= minChunkDistanceForSpecial);

        if (canSpawnSpecial && Random.Range(0, 100) < specialSpawnChance)
        {
            // --- SPAWNAR ESPECIAL (CHUNK 6) ---
            prefabToUse = specialPrefabs[Random.Range(0, specialPrefabs.Count)];
            lastSpecialChunkCoord = key; // Atualiza a posição do último especial!
        }
        else
        {
            // --- SPAWNAR COMUM ---
            if (normalPrefabs.Count > 0)
                prefabToUse = normalPrefabs[Random.Range(0, normalPrefabs.Count)];
        }

        if (prefabToUse == null) return;

        // 3. Sistema de Pool (Pega da gaveta ou cria novo)
        GameObject chunkObj = GetFromPool(prefabToUse);

        // Posiciona
        Vector3 worldPos = new Vector3(key.x * chunkSize, 0, key.y * chunkSize);
        chunkObj.transform.position = worldPos;
        chunkObj.SetActive(true);

        activeChunks.Add(key, chunkObj);
    }

    void RecycleChunk(Vector2Int key)
    {
        GameObject chunk = activeChunks[key];
        chunk.SetActive(false);
        
        string poolKey = chunk.name; // Nome do prefab
        if (!chunkPools.ContainsKey(poolKey))
        {
            chunkPools.Add(poolKey, new Queue<GameObject>());
        }
        chunkPools[poolKey].Enqueue(chunk);

        activeChunks.Remove(key);
    }

    GameObject GetFromPool(GameObject prefab)
    {
        string key = prefab.name;
        if (chunkPools.ContainsKey(key) && chunkPools[key].Count > 0)
        {
            return chunkPools[key].Dequeue();
        }
        else
        {
            GameObject newChunk = Instantiate(prefab, chunkContainer);
            newChunk.name = key; // Remove (Clone) para manter consistência
            return newChunk;
        }
    }

    // Função auxiliar para calcular distância entre chunks (tipo Manhattan ou Euclidiana)
    int GetDistance(Vector2Int a, Vector2Int b)
{
    // Retorna a maior diferença entre X ou Y. 
    // Ex: se estou em (0,0) e o chunk é (1,1), a distância é 1.
    return Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
}
}