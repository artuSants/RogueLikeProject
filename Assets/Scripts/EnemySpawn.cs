using UnityEngine;
using System.Collections;

public class EnemySpawn : MonoBehaviour
{
    [Header("Referências")]
    public GameObject enemyPrefab;
    public Camera mainCamera;
    public Transform enemyContainer; // Opcional: para organizar a cena

    [Header("Configurações de Spawn (Iniciais)")]
    [Tooltip("Altura Y onde os inimigos vão spawnar.")]
    private float spawnH = 0.5f;
    [Tooltip("Distância 'buffer' para spawnar fora da tela.")]
    private float spawnB = 2f;
    
    [Header("Controle de Dificuldade")]
    [Tooltip("Quantos inimigos spawnar no início (Tempo = 0).")]
    public int startAmount = 1;
    [Tooltip("Intervalo (em segundos) entre ondas no início.")]
    public float startInterval = 3f;

    [Space(10)]
    [Tooltip("Quantos inimigos spawnar no tempo máximo (ex: 10 min).")]
    public int maxAmount = 30;
    [Tooltip("Intervalo (em segundos) entre ondas no tempo máximo.")]
    public float minInterval = 0.5f;

    [Space(10)]
    [Tooltip("Tempo total (em segundos) para atingir a dificuldade máxima (10 min = 600s).")]
    public float maxGameTime = 120f; 


    void Start()
    {
        if (mainCamera == null) {
            mainCamera = Camera.main;
        }

        // Lógica para encontrar ou criar o container de inimigos
        if (enemyContainer == null)
        {
            GameObject containerObj = GameObject.Find("[EnemyContainer]");
            if (containerObj == null)
            {
                containerObj = new GameObject("[EnemyContainer]");
            }
            enemyContainer = containerObj.transform;
        }
        
        StartCoroutine(SpawnLoop());
    }
    
    private IEnumerator SpawnLoop()
    {
        // Loop infinito de spawn
        while (true)
        {
            // --- 1. Calcular Dificuldade Atual ---
            
            // Pega o tempo (em segundos) desde que a cena começou
            float gameTime = Time.timeSinceLevelLoad; 

            // Calcula o progresso do jogo (um valor de 0.0 a 1.0)
            // Clamp01 garante que o valor não passe de 1.0 após os 10 min
            float progress = Mathf.Clamp01(gameTime / maxGameTime);

            // --- 2. Calcular Valores Atuais ---

            // Calcula o intervalo ATUAL entre as ondas
            // Lerp = Interpolação Linear. Vai de startInterval para minInterval
            float currentInterval = Mathf.Lerp(startInterval, minInterval, progress);
            
            // Calcula a quantidade ATUAL de inimigos por onda
            int currentAmount = Mathf.RoundToInt(Mathf.Lerp(startAmount, maxAmount, progress));

            // --- 3. Esperar ---
            // Espera o tempo de intervalo calculado
            yield return new WaitForSeconds(currentInterval);

            // --- 4. Spawnar a Onda ---
            if (enemyPrefab != null)
            {
                // Faz um loop para spawnar a quantidade de inimigos da onda
                for (int i = 0; i < currentAmount; i++)
                {
                    Vector3 spawnPos = GetOffScreenSpawnPosition();
                    
                    // Spawna o inimigo como filho do 'enemyContainer'
                    Instantiate(enemyPrefab, spawnPos, Quaternion.identity, enemyContainer);
                }
            }
        }
    }

    // Sua função GetOffScreenSpawnPosition() continua IDÊNTICA.
    private Vector3 GetOffScreenSpawnPosition()
    {
        Plane groundPlane = new Plane(Vector3.up, new Vector3(0, spawnH, 0));

        // Dispara raios dos 4 cantos da tela (viewport)
        Ray rayTopLeft = mainCamera.ViewportPointToRay(new Vector3(0, 1, 0));
        Ray rayTopRight = mainCamera.ViewportPointToRay(new Vector3(1, 1, 0));
        Ray rayBottomLeft = mainCamera.ViewportPointToRay(new Vector3(0, 0, 0));
        Ray rayBottomRight = mainCamera.ViewportPointToRay(new Vector3(1, 0, 0));

        // Descobre onde esses raios atingem o plano do chão
        Vector3 worldTopLeft = Vector3.zero;
        Vector3 worldTopRight = Vector3.zero;
        Vector3 worldBottomLeft = Vector3.zero;
        Vector3 worldBottomRight = Vector3.zero;

        if (groundPlane.Raycast(rayTopLeft, out float distTL)) { worldTopLeft = rayTopLeft.GetPoint(distTL); }
        if (groundPlane.Raycast(rayTopRight, out float distTR)) { worldTopRight = rayTopRight.GetPoint(distTR); }
        if (groundPlane.Raycast(rayBottomLeft, out float distBL)) { worldBottomLeft = rayBottomLeft.GetPoint(distBL); }
        if (groundPlane.Raycast(rayBottomRight, out float distBR)) { worldBottomRight = rayBottomRight.GetPoint(distBR); }

        // --- 2. Calcula os limites REAIS (Min/Max X e Z) no mundo ---
        float xMin = Mathf.Min(worldTopLeft.x, worldBottomLeft.x);
        float xMax = Mathf.Max(worldTopRight.x, worldBottomRight.x);
        float zMin = Mathf.Min(worldBottomLeft.z, worldBottomRight.z);
        float zMax = Mathf.Max(worldTopLeft.z, worldTopRight.z);

        int side = Random.Range(0,4);

        float spawnX = 0;
        float spawnZ = 0;

        switch (side){
            case 0:
                spawnX = Random.Range(xMin, xMax);
                spawnZ = zMax + spawnB;
                break;
            case 1:
                spawnX = Random.Range(xMin, xMax);
                spawnZ = zMin - spawnB;
                break;
            case 2:
                spawnX = xMin - spawnB;
                spawnZ = Random.Range(zMin, zMax);
                break;
            case 3:
                spawnX = xMax + spawnB;
                spawnZ = Random.Range(zMin, zMax);
                break;
        }
        return new Vector3(spawnX, spawnH, spawnZ);
    } 
}