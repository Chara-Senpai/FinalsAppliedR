using UnityEngine;

[System.Serializable]
public class GameConfig
{
    [Header("Jump")]
    public float jumpSpeed = 12f;         
    [Range(0.05f, 1f)] public float fallGravityScale = 0.3f;  
    public float maxFallSpeed = 5f;                    
    [Range(0.1f, 1f)] public float airSpeedMultiplier = 0.5f;

    [Header("Health")]
    public int maxHp = 3;
    public int startingLives = 1;
    public float hurtCooldown = 1f;
    public int enemyDamage = 1;

    [Header("Enemies")]
    public int enemyCount = 8;
    public float enemySpeed = 3f;
    public float enemyPatrolRange = 6f;

    [Header("Obstacles")]
    public int groundObstacleCount = 12;
    [Range(0f, 1f)] public float hazardChance = 0.15f;

    [Header("Powerups")]
    public int powerupsPerType = 3;
    public float invincibilitySeconds = 6f;
    public int fireballsPerPickup = 5;
    public float fireballSpeed = 15f;
    public float fireballLifetime = 3f;

    [Header("Timer")]
    [Tooltip("Seconds to reach the goal. 0 = no limit (timer counts up).")]
    public float timeLimit = 90f;

    [Header("Camera Culling")]
    public float cullDistance = 100f;
}