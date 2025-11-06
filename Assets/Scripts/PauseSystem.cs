using UnityEngine;

public class PauseSystem : MonoBehaviour
{
    public static PauseSystem Instance;

    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f; // Pausa o jogo
            // Aqui você pode ativar o menu de pausa, se tiver um
        }
        else
        {
            Time.timeScale = 1f; // Retoma o jogo
            // Aqui você pode desativar o menu de pausa, se tiver um
        }
    }
}