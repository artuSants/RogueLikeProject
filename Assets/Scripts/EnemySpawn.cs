using UnityEngine;
using System.Collections;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Camera mainCamera;
    private float spawnH = 0.5f;
    private float spawnB = 2f;
    public float spawnInterval = 3f;
    void Start()
    {
        if(mainCamera == null){
            mainCamera = Camera.main;
        }
        StartCoroutine(SpawnLoop());
    }
    
    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            Vector3 spawnPos = GetOffScreenSpawnPosition();

            if (enemyPrefab != null)
            {
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            }
        }
    }

    private Vector3 GetOffScreenSpawnPosition(){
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