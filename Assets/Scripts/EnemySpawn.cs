using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemySpawn : MonoBehaviour
{
    [Header("Referências")]
    // Mudamos de GameObject único para Array []
    public GameObject[] enemyPrefabs; 
    public Camera mainCamera;

    [Header("Configurações de Spawn")]
    private float spawnH = 0.5f;
    // Spawn offset (how far off-screen enemies are placed). Increased to reduce
    // visible popping near camera edges.
    private float spawnB = 10f;
    
    [Header("Dificuldade")]
    public int startAmount = 1;
    public float startInterval = 3f;
    public int maxAmount = 30;
    public float minInterval = 0.5f;
    public float maxGameTime = 120f; 

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        StartCoroutine(SpawnLoop());
    }
    
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            float gameTime = Time.timeSinceLevelLoad; 
            float progress = Mathf.Clamp01(gameTime / maxGameTime);

            float currentInterval = Mathf.Lerp(startInterval, minInterval, progress);
            int currentAmount = Mathf.RoundToInt(Mathf.Lerp(startAmount, maxAmount, progress));

            yield return new WaitForSeconds(currentInterval);

            if (enemyPrefabs != null && enemyPrefabs.Length > 0)
            {
                for (int i = 0; i < currentAmount; i++)
                {
                    // 1. Escolhe um prefab aleatório da lista
                    GameObject randomPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

                    Vector3 spawnPos = GetOffScreenSpawnPosition();

                    // 2. Pede para o Pool criar especificamente ESSE prefab
                    GameObject enemy = EnemyPool.Instance.GetEnemy(randomPrefab);
                    
                    if (enemy == null) continue;

                    // Try to place the enemy directly on the NavMesh before activating.
                    NavMeshHit nmHit;
                    float sampleRadius = 6f;
                    if (NavMesh.SamplePosition(spawnPos, out nmHit, sampleRadius, NavMesh.AllAreas))
                    {
                        enemy.transform.position = nmHit.position;
                        enemy.transform.rotation = Quaternion.identity;
                        enemy.SetActive(true);
                    }
                    else
                    {
                        // Couldn't find NavMesh immediately — deactivate and try to place later.
                        enemy.SetActive(false);
                        StartCoroutine(PlaceEnemyWhenNavMeshAvailable(enemy, spawnPos));
                    }
                }
            }
        }
    }
    
    // Função GetOffScreenSpawnPosition mantida igual (ocultei pra economizar espaço)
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

    private IEnumerator PlaceEnemyWhenNavMeshAvailable(GameObject enemy, Vector3 desiredPos)
    {
        int attempts = 12; // try more times before giving up
        float delay = 0.25f;
        float tryRadius = 6f;

        for (int i = 0; i < attempts; i++)
        {
            yield return new WaitForSeconds(delay);

            if (enemy == null) yield break;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(desiredPos, out hit, tryRadius, NavMesh.AllAreas))
            {
                enemy.transform.position = hit.position;
                enemy.transform.rotation = Quaternion.identity;
                enemy.SetActive(true);
                yield break;
            }

            // Expand search radius slightly each attempt
            tryRadius += 4f;
        }

        // Couldn't place on NavMesh after retries: return to pool to avoid activating agent off-navmesh
        Debug.LogWarning($"EnemySpawn: failed to place '{enemy.name}' on NavMesh after {attempts} retries; returning to pool.");
        if (enemy != null)
        {
            // Return the enemy to the pool so it can be reused later
            EnemyPool.Instance.ReturnEnemy(enemy);
        }
    }
}