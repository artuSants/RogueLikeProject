using UnityEngine;

// Este 'enum' será a "chave" para sabermos qual lógica aplicar
public enum UpgradeType
{
    IncreaseMoveSpeed,
    IncreaseFireRate,
    IncreaseDamage,
    IncreaseHealth,
    IncreaseRange,
    // Adicione sua 6ª melhoria aqui
    IncreaseExpGain 
}

// Isso cria um novo item no menu "Create > Upgrades > New Upgrade"
[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Upgrades/New Upgrade")]
public class ScriptableUpgrade : ScriptableObject
{
    [Header("Informações da Melhoria")]
    public UpgradeType type;
    public string upgradeName;
    [TextArea(3, 5)]
    public string description;
    public Sprite icon;
}