using UnityEngine;

public class MovementController : MonoBehaviour
{
    private float moveSpeed = 20f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float vMove = Input.GetAxisRaw("Vertical");
        float hMove = Input.GetAxisRaw("Horizontal");

        Vector3 movimento = (Vector3.forward * moveSpeed * vMove) + (Vector3.right * moveSpeed * hMove);

        movimento = movimento.normalized;

        transform.Translate(movimento * moveSpeed * Time.deltaTime, Space.World);
    }
}
