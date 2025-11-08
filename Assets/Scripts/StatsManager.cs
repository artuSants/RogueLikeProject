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