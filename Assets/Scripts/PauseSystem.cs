using UnityEngine;
using TMPro;

public class PauseSystem : MonoBehaviour
{
    public static PauseSystem Instance;
    public GameObject pauseScreen;

    public TextMeshProUGUI healthText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI rangeText;
    public TextMeshProUGUI atkSpeedText;
    public TextMeshProUGUI moveSpeedText;
    public TextMeshProUGUI expText;

    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        pauseScreen.SetActive(false);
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
            UpdateStatusUI();
            pauseScreen.SetActive(true);
            // Aqui você pode ativar o menu de pausa, se tiver um
        }
        else
        {
            Time.timeScale = 1f; // Retoma o jogo
            pauseScreen.SetActive(false);
            // Aqui você pode desativar o menu de pausa, se tiver um
        }
    }
    void UpdateStatusUI()
    {
        healthText.text = $"HP: {StatsManager.Instance.currentHealth} / {StatsManager.Instance.maxHealth}";
        damageText.text = $"Damage: {StatsManager.Instance.bDamage}";
        rangeText.text = $"Range: {StatsManager.Instance.atkRange}";
        atkSpeedText.text = $"Atk Speed: {StatsManager.Instance.fireRate}";
        moveSpeedText.text = $"Move Speed: {StatsManager.Instance.moveSpeed}";
        expText.text = $"EXP: x{LevelSystem.Instance.expGainMultiplier}";
    }
}