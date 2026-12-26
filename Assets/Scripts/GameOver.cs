using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public static GameOver Instance;
    public GameObject gameOverScreen;

    [Tooltip("Opcional: texto na tela de Game Over para o resumo da run e os recordes. Pode deixar vazio.")]
    public TextMeshProUGUI statsText;

    private bool runRecorded = false;
    void Awake()
    {
        Instance = this;
    }
    public void ShowGameOverScreen()
    {
        // Grava a run uma única vez (tempo, nível, kills e recordes)
        if (!runRecorded)
        {
            runRecorded = true;
            int level = LevelSystem.Instance != null ? LevelSystem.Instance.level : 1;
            MetaProgression.RecordRun(Time.timeSinceLevelLoad, level);
        }

        if (statsText != null)
        {
            statsText.text = MetaProgression.GetSummaryText();
        }

        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}