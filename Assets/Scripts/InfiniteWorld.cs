using System.Collections.Generic;
using UnityEngine;

public class InfiniteWorld : MonoBehaviour{
    public List<GameObject> terrainChunks;
    public GameObject player;
    public float checkRadius;
    Vector3 noTerrainPosition;
    MovementController mc;
}