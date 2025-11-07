using UnityEngine;
using UnityEngine.UI; // Importe para usar a Barra (Slider)
using TMPro; // Importe para usar o TextMeshPro (opcional, para texto)

public class LevelSystem : MonoBehaviour
{
    // --- Variáveis de Singleton ---
    // O 'Instance' (Singleton) é uma forma fácil de
    // qualquer script (como o do inimigo) encontrar este script.
    public static LevelSystem Instance;

    [Header("Configurações de Nível")]
    public int level = 1;
    public float expGainMultiplier = 1f; // Multiplicador de EXP (pode ser usado para bônus)
    public float currentExp = 0f;
    public float expToNextLevel = 100f;
    
    [Tooltip("A cada nível, a EXP necessária será multiplicada por este valor.")]
    public float expMultiplier = 1.2f; // Ex: Nível 1=100, Nível 2=120, Nível 3=144...

    [Header("Referências da UI")]
    [Tooltip("Arraste sua Barra de EXP (Slider) para cá.")]
    public Slider expBar;

    [Tooltip("Arraste seu Texto de Nível (TextMeshPro) para cá.")]
    public TextMeshProUGUI levelText;
    

    // --- Setup do Singleton ---
    void Awake()
    {
        // Configura o Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Garante que só exista um LevelSystem
        }
    }

    void Start()
    {
        // Atualiza a UI no início do jogo
        UpdateUI();
    }

    /// <summary>
    /// A função principal que outros scripts chamarão para dar EXP.
    /// </summary>
    public void GainExp(float amount)
    {
        // Adiciona a EXP
        currentExp += amount * expGainMultiplier;
        Debug.Log($"Ganhou {amount} EXP. Total: {currentExp} / {expToNextLevel}");

        // --- A Lógica de Level Up ---
        // Usamos 'while' em vez de 'if' caso o jogador
        // ganhe EXP suficiente para vários níveis de uma vez.
        while (currentExp >= expToNextLevel)
        {
            // Reseta a barra e sobe o nível
            LevelUp();
        }

        // Atualiza a barra de EXP e o texto
        UpdateUI();
    }

    /// <summary>
    /// Chamado quando o jogador sobe de nível.
    /// </summary>
    private void LevelUp()
    {
        // 1. Sobe o nível
        level++;
        
        // 2. "Reseta" a barra, mas mantém a EXP que sobrou.
        // Ex: Tinha 110/100. Vai para 10/120.
        currentExp = currentExp - expToNextLevel; // ou currentExp -= expToNextLevel;

        // 3. Aumenta a dificuldade para o próximo nível
        expToNextLevel = expToNextLevel * expMultiplier; // Ou: expToNextLevel *= expMultiplier;

        // Feedback
        Debug.Log($"LEVEL UP! Nível atual: {level}. Próximo nível em {expToNextLevel} EXP.");

        // (Opcional) Chame aqui sua lógica de "escolher upgrade"
        UpgradeManager.Instance.ShowUpgradeScreen();
    }

    /// <summary>
    /// Atualiza os elementos da UI (Barra e Texto).
    /// </summary>
    private void UpdateUI()
    {
        if (expBar != null)
        {
            // Define o máximo da barra (quanto é 100%)
            expBar.maxValue = expToNextLevel;
            // Define o valor atual
            expBar.value = currentExp;
        }

        if (levelText != null)
        {
            levelText.text = "Lvl: " + level;
        }
    }
}