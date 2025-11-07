using UnityEngine;

public class PauseSystem : MonoBehaviour
{
    public static PauseSystem Instance;
<<<<<<< Updated upstream
=======
    public GameObject pauseScreen;

    public TextMeshProUGUI healthText;
    public TextMeshProUGUI damageText;
    public TextMeshProUGUI rangeText;
    public TextMeshProUGUI atkSpeedText;
    public TextMeshProUGUI moveSpeedText;
    public TextMeshProUGUI bulletAmountText;
    public TextMeshProUGUI expText;
>>>>>>> Stashed changes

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
<<<<<<< Updated upstream
=======
    void UpdateStatusUI()
    {
        healthText.text = $"HP: {StatsManager.Instance.currentHealth} / {StatsManager.Instance.maxHealth}";
        damageText.text = $"Damage: {StatsManager.Instance.bDamage}";
        rangeText.text = $"Range: {StatsManager.Instance.atkRange}";
        atkSpeedText.text = $"Atk Speed: {StatsManager.Instance.fireRate}";
        moveSpeedText.text = $"Move Speed: {StatsManager.Instance.moveSpeed}";
        bulletAmountText.text = $"Bullet Amount: {StatsManager.Instance.bulletAmount}";
        expText.text = $"EXP: x{LevelSystem.Instance.expGainMultiplier}";
    }
>>>>>>> Stashed changes
}