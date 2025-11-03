using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerTransform;
    private Vector3 offset;

    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        offset = transform.position - playerTransform.position;
    }
    void LateUpdate()
    {
        transform.position = playerTransform.position + offset;
    }
}