using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic; // Para usar Listas
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc; // Para usar 'OrderBy' para aleatorizar

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Referências dos Componentes")]
    public PlayerHealth playerHealth;

    [Header("Referências da UI")]
    public GameObject upgradePanel; // Arraste seu UpgradePanel
    public Button optionCard1;
    public Button optionCard2;
    public Button optionCard3;

    // Referências de texto/imagem DENTRO dos cartões
    // (Você precisará de 3 conjuntos - este é só para o Cartão 1)
    // public TextMeshProUGUI option1_Name;
    // public TextMeshProUGUI option1_Desc;
    // public Image option1_Icon;
    // (Repita para option2 e option3)
    [Header("Incremento de Status")]
    public float increaseHp = 20f;
    public int IncreaseBulletValue = 1;
    public float increaseSpeed = 2f;
    public float increaseFireRate = 1f;
    public float increaseBulletDamage = 10f;
    public float increaseAtkRange = 2f;
    public float increaseEXP = 0.5f;

    [Header("Pool de Melhorias")]
    [Tooltip("Arraste TODOS os seus 6 'ScriptableUpgrade' assets para cá.")]
    public List<ScriptableUpgrade> allUpgrades;

    // Lista privada para guardar as 3 opções atuais
    private List<ScriptableUpgrade> currentOptions;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Garante que o painel está desligado no início
        upgradePanel.SetActive(false);

        // --- CORREÇÃO: Encontrar o PlayerHealth automaticamente ---
        if (playerHealth == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                playerHealth = p.GetComponent<PlayerHealth>();
            }
            
            if (playerHealth == null)
            {
                Debug.LogError("UpgradeManager: Não achei o PlayerHealth! O upgrade de vida vai travar o jogo.");
            }
        }
        // ----------------------------------------------------------
    }

    /// <summary>
    /// Esta é a função que o LevelSystem chamará!
    /// </summary>
    public void ShowUpgradeScreen()
    {
        // 1. Pausa o jogo
        Time.timeScale = 0f;

        // 2. Pega 3 melhorias aleatórias e únicas
        currentOptions = GetRandomUpgrades(3);

        // 3. Atualiza a UI dos 3 cartões
        // (Isso é simplificado. Você precisará atualizar texto e imagens)
        UpdateOptionCard(optionCard1, currentOptions[0], 0);
        UpdateOptionCard(optionCard2, currentOptions[1], 1);
        UpdateOptionCard(optionCard3, currentOptions[2], 2);

        // 4. Mostra o painel
        upgradePanel.SetActive(true);
    }

    /// <summary>
    /// Pega 'count' melhorias aleatórias da lista principal
    /// </summary>
    private List<ScriptableUpgrade> GetRandomUpgrades(int count)
    {
        // Cria uma cópia da lista
        List<ScriptableUpgrade> availableUpgrades = new List<ScriptableUpgrade>();

        foreach (ScriptableUpgrade upgrade in allUpgrades)
        {
            bool isMaxedOut = false;

            switch (upgrade.type)
            {
                case UpgradeType.IncreaseBulletAmount:
                    if (StatsManager.Instance.bulletAmount >= 5)
                    {
                        isMaxedOut = true;
                    }
                    break;
                default:
                    break;

            }
            if (isMaxedOut == false)
            {
                availableUpgrades.Add(upgrade);
            }
        }
        // Aleatoriza a ordem da lista (usando Linq)
        availableUpgrades = availableUpgrades.OrderBy(x => Random.value).ToList();

        // Pega os primeiros 'count' itens da lista aleatorizada
        return availableUpgrades.Take(count).ToList();
    }

    /// <summary>
    /// Configura um cartão de UI (botão) com os dados da melhoria
    /// </summary>
    private void UpdateOptionCard(Button cardButton, ScriptableUpgrade upgrade, int optionIndex)
    {
        // --- LÓGICA CORRIGIDA ---
        // Vamos encontrar os filhos PELO NOME, como na sua Hierarquia

        Transform cardTransform = cardButton.transform;

        // 1. Encontra o objeto 'upgradeName' e seu componente de texto
        TextMeshProUGUI nameText = cardTransform.Find("upgradeName").GetComponent<TextMeshProUGUI>();

        // 2. Encontra o objeto 'description' e seu componente de texto
        TextMeshProUGUI descText = cardTransform.Find("description").GetComponent<TextMeshProUGUI>();

        // 3. Encontra o objeto 'Image' e seu componente de Imagem
        Image iconImage = cardTransform.Find("Image").GetComponent<Image>();


        // --- ATUALIZA A UI ---

        // Atualiza o Nome
        if (nameText != null)
        {
            nameText.text = upgrade.upgradeName;
        }
        else
        {
            Debug.LogError("Não foi possível encontrar 'upgradeName' em " + cardButton.name);
        }

        // ATUALIZA A DESCRIÇÃO (A PARTE QUE FALTAVA)
        if (descText != null)
        {
            descText.text = upgrade.description;
        }
        else
        {
            Debug.LogError("Não foi possível encontrar 'description' em " + cardButton.name);
        }

        // Atualiza o Ícone
        if (iconImage != null)
        {
            iconImage.sprite = upgrade.icon;

            // Opcional: esconde o ícone se não houver sprite
            iconImage.enabled = (upgrade.icon != null);
        }
        else
        {
            Debug.LogError("Não foi possível encontrar 'Image' em " + cardButton.name);
        }

        // --- ATUALIZA O CLIQUE DO BOTÃO ---
        // Limpa qualquer clique antigo e adiciona o novo
        cardButton.onClick.RemoveAllListeners();
        cardButton.onClick.AddListener(() => SelectUpgrade(optionIndex));
    }

    /// <summary>
    /// Esta função é chamada QUANDO o jogador CLICA em um cartão (botão)
    /// </summary>
    public void SelectUpgrade(int optionIndex)
    {
        // 1. Pega a melhoria que foi escolhida
        ScriptableUpgrade chosenUpgrade = currentOptions[optionIndex];

        // 2. Aplica a lógica da melhoria
        ApplyUpgrade(chosenUpgrade.type);

        // 3. Esconde o painel
        upgradePanel.SetActive(false);

        // 4. Despausa o jogo
        Time.timeScale = 1f;
    }

    /// <summary>
    /// A lógica principal - o que cada melhoria FAZ
    /// </summary>
    private void ApplyUpgrade(UpgradeType type)
    {
        Debug.Log("Aplicando Melhoria: " + type.ToString());

        switch (type)
        {
            case UpgradeType.IncreaseMoveSpeed:
                // Você precisará expor 'moveSpeed' no seu MovementController
                StatsManager.Instance.moveSpeed += increaseSpeed;
                break;

            case UpgradeType.IncreaseFireRate:
                StatsManager.Instance.fireRate += increaseFireRate; // Aumenta 0.5 tiros/seg
                break;

            case UpgradeType.IncreaseDamage:
                // Você precisará expor 'damage' no seu Projetil
                // (Isso é mais complexo, pode exigir um script 'StatsManager')
                StatsManager.Instance.bDamage += increaseBulletDamage; // Cuidado aqui!
                break;

            case UpgradeType.IncreaseHealth:
                StatsManager.Instance.maxHealth += increaseHp; // Aumenta a vida máxima
                StatsManager.Instance.currentHealth += increaseHp; // Cura o jogador
                playerHealth.healthBar.UpdateHealthBar(StatsManager.Instance.currentHealth, StatsManager.Instance.maxHealth);
                break;

            case UpgradeType.IncreaseRange:
                StatsManager.Instance.atkRange += increaseAtkRange; // Aumenta o alcance
                break;

            case UpgradeType.IncreaseExpGain:
                // Você precisará adicionar um multiplicador no LevelSystem
                LevelSystem.Instance.expGainMultiplier += increaseEXP;
                break;
            case UpgradeType.IncreaseBulletAmount:
                StatsManager.Instance.bulletAmount += IncreaseBulletValue;
                break;
        }
    }
}