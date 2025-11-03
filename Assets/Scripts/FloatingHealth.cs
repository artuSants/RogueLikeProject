using UnityEngine;
using UnityEngine.UI;
public class FloatingHealth : MonoBehaviour
{
    public Slider slider;
    private Camera mainCamera;
    public Transform target;
    void Update()
    {
        mainCamera = Camera.main;
        transform.rotation = mainCamera.transform.rotation;
    }
    public void UpdateHealthBar(float current, float max)
    {
        slider.value = current / max;
    }
}
