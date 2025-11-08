using UnityEngine;
using UnityEngine.UI;
public class FloatingHealth : MonoBehaviour
{
    public Slider slider;
    private Camera mainCamera;
    void Start()
    {
        mainCamera = Camera.main;
    }
    void LateUpdate()
    {
        
        transform.rotation = mainCamera.transform.rotation;
    }
    public void UpdateHealthBar(float current, float max)
    {
        slider.value = current / max;
    }
}
