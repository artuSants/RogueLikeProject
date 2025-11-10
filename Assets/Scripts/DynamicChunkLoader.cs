using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Unity.AI.Navigation;

public class DynamicChunkLoader : MonoBehaviour
{
    [Header("Referências")]
    public Transform player;
    public List<GameObject> chunkPrefabs;

    [Header("Configurações do Mundo")]
    public float chunkSize = 90f;
    public int loadRadius = 1;

    // --- Variáveis Privadas ---
    private Transform chunkContainer;
    private Vector2Int currentPlayerChunk;
    private Dictionary<Vector2Int, GameObject> activeChunks = new Dictionary<Vector2Int, GameObject>();
    private Queue<GameObject> chunkPool = new Queue<GameObject>();

    private NavMeshSurface navMeshSurface;
    private bool isBakingNavMesh = false;

    void Start()
    {
        navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface == null)
        {
            Debug.LogError("DynamicWorldLoader: Não foi encontrado um componente 'NavMeshSurface'!");
        }
        
        chunkContainer = new GameObject("[ChunkContainer]").transform;
        
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }

        if (player == null)
        {
            Debug.LogError("DynamicChunkLoader: Jogador não encontrado!");
            this.enabled = false;
            return;
        }

        // 3. Carrega os chunks iniciais
        currentPlayerChunk = GetChunkCoordsFromPosition(player.position);
        UpdateChunks(); // Esta função não vai mais fazer o bake

        // 4. FAZ O BAKE INICIAL (e único síncrono)
        // (Removido daqui, será chamado pelo UpdateChunks via Rebake)
        if (navMeshSurface != null)
        {
            // REMOVIDO: navMeshSurface.BuildNavMesh();
            // Em vez disso, chamamos o Rebake assíncrono
            StartCoroutine(RebakeNavMesh());
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector2Int newPlayerChunk = GetChunkCoordsFromPosition(player.position);
        
        if (newPlayerChunk != currentPlayerChunk && !isBakingNavMesh)
        {
            currentPlayerChunk = newPlayerChunk;
            UpdateChunks(); // 1. Atualiza os terrenos
            StartCoroutine(RebakeNavMesh()); // 2. Manda fazer o bake ASSÍNCRONO
        }
    }

    Vector2Int GetChunkCoordsFromPosition(Vector3 pos)
    {
        int x = Mathf.RoundToInt(pos.x / chunkSize);
        int z = Mathf.RoundToInt(pos.z / chunkSize);
        return new Vector2Int(x, z);
    }

    void UpdateChunks()
    {
        // --- 1. PASSO DE DESATIVAÇÃO (UNLOAD) ---
        List<Vector2Int> chunksToDisable = new List<Vector2Int>();
        foreach (Vector2Int key in activeChunks.Keys)
        {
            float distanceX = Mathf.Abs(key.x - currentPlayerChunk.x);
            float distanceZ = Mathf.Abs(key.y - currentPlayerChunk.y);

            if (distanceX > loadRadius || distanceZ > loadRadius)
            {
                chunksToDisable.Add(key);
            }
        }
        
        foreach (Vector2Int key in chunksToDisable)
        {
            GameObject chunkToDisable = activeChunks[key];
            chunkToDisable.SetActive(false);
            chunkPool.Enqueue(chunkToDisable);
            activeChunks.Remove(key);
        }

        // --- 2. PASSO DE ATIVAÇÃO (LOAD) ---
        for (int x = -loadRadius; x <= loadRadius; x++)
        {
            for (int z = -loadRadius; z <= loadRadius; z++)
            {
                Vector2Int key = new Vector2Int(currentPlayerChunk.x + x, currentPlayerChunk.y + z);

                if (!activeChunks.ContainsKey(key))
                {
                    LoadChunk(key);
                }
            }
        }
        
        // **REMOVIDO DAQUI!**
        // O "bake" não é mais feito aqui. Ele é chamado no Update()
        // DEPOIS que esta função termina.
        // if (navMeshSurface != null)
        // {
        //     navMeshSurface.BuildNavMesh(); 
        // }
    }

    void LoadChunk(Vector2Int key)
    {
        GameObject chunkToLoad;

        if (chunkPool.Count > 0)
        {
            chunkToLoad = chunkPool.Dequeue();
        }
        else
        {
            GameObject prefab = chunkPrefabs[Random.Range(0, chunkPrefabs.Count)];
            chunkToLoad = Instantiate(prefab, chunkContainer);
        }

        Vector3 position = new Vector3(key.x * chunkSize, 0, key.y * chunkSize);
        chunkToLoad.transform.position = position;
        chunkToLoad.SetActive(true);
        activeChunks.Add(key, chunkToLoad);
    }
    
    // **FUNÇÃO DE REBAKE TOTALMENTE MODIFICADA**
    IEnumerator RebakeNavMesh()
    {
        isBakingNavMesh = true;

        // Pega os dados da NavMesh (NavMeshData) que o Surface usa
        NavMeshData navData = navMeshSurface.navMeshData;
        
        // UpdateNavMesh é a versão NÃO-BLOQUEANTE (assíncrona).
        // Ela retorna uma operação que podemos aguardar.
        AsyncOperation operation = navMeshSurface.UpdateNavMesh(navData);

        // Espera a operação terminar (em segundo plano) sem travar o jogo
        while (!operation.isDone)
        {
            yield return null; // Espera o próximo frame
        }
        
        // O "for" de 4 frames não é mais necessário,
        // pois estamos esperando a operação real terminar.

        isBakingNavMesh = false;
    }
}