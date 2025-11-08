using UnityEngine;
using TMPro;

public class TimerController : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float elapsedTime;

    void Update()
    {
        elapsedTime = Time.timeSinceLevelLoad;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);

        string timeString = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timerText != null)
        {
            timerText.text = timeString;
        }
    }
    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}