using UnityEngine;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance;
    [Header("Stats do Tiro")]
    public float bDamage = 20f;
    public float fireRate = 1f;
    public float atkRange = 30f;
    public int bulletAmount = 1;
    public float angleSpacing = 6f;

    [Header("Stats do Jogador")]
    public float maxHealth = 50f;
    public float currentHealth;
    public float moveSpeed = 20f;
    [Header("Enemy Scaling")]
    [Tooltip("Percent increase of enemy max health per minute. Example: 5 means +5% per minute (not too fast). Set 0 to disable.")]
    public float enemyHealthGrowthPercentPerMinute = 5f;
    [Tooltip("Percent increase of enemy move speed per minute. Example: 5 means +5% per minute.")]
    public float enemySpeedGrowthPercentPerMinute = 2f;
    [Tooltip("Percent increase of enemy damage per minute.")]
    public float enemyDamageGrowthPercentPerMinute = 5f;

    /// <summary>
    /// Returns a multiplier to apply to enemy base max health based on elapsed level time.
    /// Multiplier = 1 + (percentPerMinute/100) * minutesElapsed
    /// </summary>
    public float GetEnemyHealthMultiplier()
    {
        if (enemyHealthGrowthPercentPerMinute == 0f) return 1f;
        float minutes = Time.timeSinceLevelLoad / 60f;
        return 1f + (enemyHealthGrowthPercentPerMinute * 0.01f) * minutes;
    }

    public float GetEnemySpeedMultiplier()
    {
        if (enemySpeedGrowthPercentPerMinute == 0f) return 1f;
        float minutes = Time.timeSinceLevelLoad / 60f;
        return 1f + (enemySpeedGrowthPercentPerMinute * 0.01f) * minutes;
    }
    public float GetEnemyDamageMultiplier()
    {
        if (enemyDamageGrowthPercentPerMinute == 0f) return 1f;
        float minutes = Time.timeSinceLevelLoad / 60f;
        return 1f + (enemyDamageGrowthPercentPerMinute * 0.01f) * minutes;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject); // Garante que só exista um LevelSystem
        }
    }
}