using UnityEngine;

public class ShootController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform mira;
    public GameObject[] allObj;
    public GameObject nearest;
    float distance;
    float nearestDistance;

       // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allObj = GameObject.FindGameObjectsWithTag("Enemy");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
