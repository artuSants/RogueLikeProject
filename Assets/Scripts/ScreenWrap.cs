using UnityEngine;
using System.Collections;

// Esse script não será utilizado no projeto final, mas serve como exemplo de como fazer o "screen wrap".
public class ScreenWrap : MonoBehaviour
{
    public Camera mainCamera;

    private Rigidbody rb;

    private float buffer = 0.05f;

    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        TryGetComponent<Rigidbody>(out rb);
    }
    void LateUpdate()
    {
        float fixedHeight = transform.position.y;

        Vector3 viewportPos = mainCamera.WorldToViewportPoint(transform.position);

        bool hasTp = false;

        if (viewportPos.x < (0 - buffer))
        {
            viewportPos.x = 1 + buffer;
            hasTp = true;
        }
        else if (viewportPos.x > (1 + buffer))
        {
            viewportPos.x = 0 - buffer;
            hasTp = true;
        }

        if (viewportPos.y < (0 - buffer))
        {
            viewportPos.y = 1 + buffer;
            hasTp = true;
        }
        else if (viewportPos.y > (1 + buffer))
        {
            viewportPos.y = 0 - buffer;
            hasTp = true;
        }

        if (hasTp)
        {
            Ray ray = mainCamera.ViewportPointToRay(viewportPos);

            Plane floorPlane = new Plane(Vector3.up, new Vector3(0, fixedHeight, 0));
            if(floorPlane.Raycast(ray, out float distance))
            {
                Vector3 newWorldPos = ray.GetPoint(distance);
                // Apenas defina a posição do transform.
                // Isso funciona perfeitamente para objetos normais
                // E também para Rigidbodies cinemáticos (Is Kinematic = true).
                transform.position = newWorldPos;
            }
            
        }
    }
}