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
    public TextMeshProUGUI bulletAmountText;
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
            Time.timeScale = 0f;
            pauseScreen.SetActive(true);
            UpdateStatusUI();
        }
        else
        {
            Time.timeScale = 1f;
            pauseScreen.SetActive(false);
        }
    }
    void UpdateStatusUI()
    {
        healthText.text = $"HP: {StatsManager.Instance.currentHealth} / {StatsManager.Instance.maxHealth}";
        damageText.text = $"Dano: {StatsManager.Instance.bDamage}";
        rangeText.text = $"Alcance: {StatsManager.Instance.atkRange}";
        atkSpeedText.text = $"Vel. de Ataque: {StatsManager.Instance.fireRate}";
        moveSpeedText.text = $"Vel. de Movimento: {StatsManager.Instance.moveSpeed}";
        bulletAmountText.text = $"Quantidade de Projéteis: {StatsManager.Instance.bulletAmount}";
        expText.text = $"EXP: x{LevelSystem.Instance.expGainMultiplier}";
    }
}