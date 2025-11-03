using UnityEngine;

public class MovementController : MonoBehaviour
{
    private float moveSpeed = 20f;
    private float rotationSpeed = 50f;
    public ShootController shootController;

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

        if (shootController.nearestEnemy == null)
        {
            if (movimento.magnitude > 0.1f)
            {
                // --- CORREÇÃO 3: Sintaxe da Rotação ---
                // A sintaxe 'transform.Rotate(...)' estava incorreta.
                // Usamos LookRotation para mirar na direção e Slerp para suavizar.
                Quaternion lookRotation = Quaternion.LookRotation(movimento);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
            }
        }
        transform.Translate(movimento * moveSpeed * Time.deltaTime, Space.World);
    }
}
