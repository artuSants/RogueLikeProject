using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStats", menuName = "Enemy/Stats")]
public class EnemyStatsSO : ScriptableObject
{
    [Header("Status Básicos")]
    public string enemyName;
    public float maxHealth = 100f;
    public float expOnDeath = 15f;

    [Header("Movimento e Combate")]
    public float baseMoveSpeed = 5f;
    public float maxSpeed = 15f;
    public float damage = 10f;
}