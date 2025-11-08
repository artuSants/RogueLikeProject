using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Necessário para Dicionários e Listas!
using UnityEngine.AI;
using Unity.AI.Navigation;

public class DynamicChunkLoader : MonoBehaviour
{
    [Header("Referências")]
    [Tooltip("Arraste o Transform do seu Jogador para cá.")]
    public Transform player;
    
    [Tooltip("Arraste TODOS os seus Prefabs de Chunk aleatórios para esta lista.")]
    public List<GameObject> chunkPrefabs; // <-- AGORA É UMA LISTA ALEATÓRIA

    [Header("Configurações do Mundo")]
    [Tooltip("O tamanho (largura/comprimento) de UM chunk. (Ex: 100)")]
    public float chunkSize = 90f; // <-- MUITO IMPORTANTE: Deve ser o tamanho do seu Terrain
    
    [Tooltip("O 'raio de visão' em chunks. 1 = 3x3, 2 = 5x5, 3 = 7x7.")]
    public int loadRadius = 1; // 2 resulta em um grid de 5x5

    // --- Variáveis Privadas ---
    private Transform chunkContainer;
    private Vector2Int currentPlayerChunk; // A coordenada (ex: [1,2]) do chunk onde o jogador está

    // Cérebro 1: Rastreia os chunks ATIVOS na cena
    private Dictionary<Vector2Int, GameObject> activeChunks = new Dictionary<Vector2Int, GameObject>();

    // Cérebro 2: Guarda os chunks INATIVOS (desabilitados) para reutilizar
    private Queue<GameObject> chunkPool = new Queue<GameObject>();

    private NavMeshSurface navMeshSurface;
    private bool isBakingNavMesh = false;

    void Start()
    {
        navMeshSurface = GetComponent<NavMeshSurface>();
        if (navMeshSurface == null)
        {
            Debug.LogError("DynamicWorldLoader: Não foi encontrado um componente 'NavMeshSurface' neste objeto!");
        }
        // 1. Cria um "container" limpo para guardar os chunks na Hierarquia
        chunkContainer = new GameObject("[ChunkContainer]").transform;
        
        // 2. Encontra o jogador automaticamente se ele não foi arrastado
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").transform;
        }

        if (player == null)
        {
            Debug.LogError("DynamicChunkLoader: Jogador não encontrado! Desativando script.");
            this.enabled = false;
            return;
        }

        // 3. Carrega os chunks iniciais ao redor do jogador
        currentPlayerChunk = GetChunkCoordsFromPosition(player.position);

        UpdateChunks();
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
    }

    void Update()
    {
        if (player == null) return;

        // 1. Descobre em qual "chunk" o jogador está agora
        Vector2Int newPlayerChunk = GetChunkCoordsFromPosition(player.position);
        
        // 2. Só atualiza o mundo se o jogador MUDOU de chunk
        if (newPlayerChunk != currentPlayerChunk && !isBakingNavMesh)
        {
            currentPlayerChunk = newPlayerChunk;
            UpdateChunks(); // Chama a função principal de carregar/descarregar
            StartCoroutine(RebakeNavMesh());
        }
    }

    /// <summary>
    /// Converte uma posição do mundo (ex: [120, 0, 80]) em uma coordenada de chunk (ex: [1, 1])
    /// </summary>
    Vector2Int GetChunkCoordsFromPosition(Vector3 pos)
    {
        int x = Mathf.RoundToInt(pos.x / chunkSize);
        int z = Mathf.RoundToInt(pos.z / chunkSize);
        return new Vector2Int(x, z);
    }

    /// <summary>
    /// A função principal: ativa chunks necessários e desativa chunks distantes.
    /// </summary>
    void UpdateChunks()
    {
        // --- 1. PASSO DE DESATIVAÇÃO (UNLOAD) ---
        // Vamos checar quais chunks ativos não são mais necessários

        // Cria uma lista dos chunks que precisam ser desabilitados
        List<Vector2Int> chunksToDisable = new List<Vector2Int>();
        
        // Loop por todos os chunks que estão ATIVOS no momento
        foreach (Vector2Int key in activeChunks.Keys)
        {
            // Calcula a distância do chunk até o jogador
            float distanceX = Mathf.Abs(key.x - currentPlayerChunk.x);
            float distanceZ = Mathf.Abs(key.y - currentPlayerChunk.y);

            // Se a distância for MAIOR que o nosso raio de visão...
            if (distanceX > loadRadius || distanceZ > loadRadius)
            {
                // ...marca ele para ser desabilitado.
                chunksToDisable.Add(key);
            }
        }
        
        // Agora, desabilita e "guarda na piscina" (pool) os chunks marcados
        foreach (Vector2Int key in chunksToDisable)
        {
            // 1. Pega o GameObject
            GameObject chunkToDisable = activeChunks[key];
            
            // 2. Desabilita (ele vai sumir da cena)
            chunkToDisable.SetActive(false);
            
            // 3. Guarda na "piscina" (pool) para reutilizar
            chunkPool.Enqueue(chunkToDisable);
            
            // 4. Remove da lista de chunks ativos
            activeChunks.Remove(key);
        }

        // --- 2. PASSO DE ATIVAÇÃO (LOAD) ---
        // Agora vamos checar todos os chunks que DEVEM existir

        for (int x = -loadRadius; x <= loadRadius; x++)
        {
            for (int z = -loadRadius; z <= loadRadius; z++)
            {
                // Calcula a coordenada do chunk que queremos (ex: [0,0], [0,1], [1,0], etc.)
                Vector2Int key = new Vector2Int(currentPlayerChunk.x + x, currentPlayerChunk.y + z);

                // Se este chunk AINDA NÃO existe na lista de ativos...
                if (!activeChunks.ContainsKey(key))
                {
                    // ...precisamos carregar um!
                    LoadChunk(key);
                }
            }
        }
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh(); // Este é o "Bake" por código
        }
    }

    /// <summary>
    /// Pega um chunk da "piscina" (pool) ou cria um novo se a piscina estiver vazia.
    /// </summary>
    void LoadChunk(Vector2Int key)
    {
        GameObject chunkToLoad;

        if (chunkPool.Count > 0)
        {
            // --- A) TEM CHUNK PARA REUTILIZAR ---
            // Pega um chunk da piscina
            chunkToLoad = chunkPool.Dequeue();
        }
        else
        {
            // --- B) PISCINA VAZIA, CRIAR UM NOVO ---
            // Pega um prefab ALEATÓRIO da sua lista
            GameObject prefab = chunkPrefabs[Random.Range(0, chunkPrefabs.Count)];

            // Cria o novo chunk
            chunkToLoad = Instantiate(prefab, chunkContainer);
        }

        // --- 3. POSICIONA E ATIVA O CHUNK ---
        // Calcula a posição correta no mundo
        Vector3 position = new Vector3(key.x * chunkSize, 0, key.y * chunkSize);
        chunkToLoad.transform.position = position;

        // Ativa o chunk (faz ele aparecer na cena)
        chunkToLoad.SetActive(true);

        // Adiciona na lista de chunks ativos
        activeChunks.Add(key, chunkToLoad);
    }
    IEnumerator RebakeNavMesh()
    {
        isBakingNavMesh = true;

        yield return null; // Espera um frame para garantir que tudo foi atualizado

        navMeshSurface.BuildNavMesh();

        // 2. CORRIGE O WARNING "JobTempAlloc"
        // O warning diz que a memória temporária não pode ter mais de 4 frames.
        // Então, esperamos 4 frames para dar tempo à Unity de limpar
        // a memória do "bake" antes de permitirmos um novo.
        for (int i = 0; i < 4; i++) 
        {
            yield return null;
        }

        isBakingNavMesh = false;
    }
}