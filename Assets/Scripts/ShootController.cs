using UnityEngine;

public class ShootController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform mira;
    public Camera mainCamera;

    private float shotForce = 50f;

    private Plane groundPlane;

    private Vector3 targetPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groundPlane = new Plane(Vector3.up, new Vector3(0, transform.position.y,0));
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if(groundPlane.Raycast(ray, out float distance)){
            Vector3 targetPoint = ray.GetPoint(distance);

            Vector3 lookDirection = targetPoint - transform.position;

            lookDirection.y=0;

            transform.rotation = Quaternion.LookRotation(lookDirection);
        }
        if(Input.GetMouseButtonDown(0)){
            Disparar(targetPoint);
        }
    }
    void Disparar(Vector3 targetPoint){
        Vector3 direction = (targetPoint - mira.position).normalized;

        GameObject projetil = Instantiate(bulletPrefab, mira.position, Quaternion.identity);

        Rigidbody rb = projetil.GetComponent<Rigidbody>();
        if(rb != null){
            rb.AddForce(direction*shotForce, ForceMode.Impulse);
        }
        Destroy(projetil, 1f);
    }
}
