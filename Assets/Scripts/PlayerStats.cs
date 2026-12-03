using UnityEngine;

// Only job: hold the player's HP, lives, powerup timers, and the rules for changing them.
public class PlayerStats
{
    public int MaxHp { get; private set; }
    public int Hp { get; private set; }
    public int Lives { get; private set; }
    public int FireballAmmo { get; private set; }
    public float InvincibleTimeLeft { get; private set; }

    public bool IsInvincible => InvincibleTimeLeft > 0f;
    public bool IsDead => Hp <= 0;

    private readonly float hurtCooldownDuration;
    private float hurtCooldown;

    public PlayerStats(int maxHp, int startingLives, float hurtCooldownDuration)
    {
        MaxHp = maxHp;
        Hp = maxHp;
        Lives = startingLives;
        this.hurtCooldownDuration = hurtCooldownDuration;
    }

    public void Tick(float deltaTime)
    {
        hurtCooldown = Mathf.Max(0f, hurtCooldown - deltaTime);
        InvincibleTimeLeft = Mathf.Max(0f, InvincibleTimeLeft - deltaTime);
    }
    
    public void TakeDamage(int amount)
    {
        if (IsInvincible || hurtCooldown > 0f || IsDead) return;
        Hp = Mathf.Max(0, Hp - amount);
        hurtCooldown = hurtCooldownDuration;
    }

    public void Kill()
    {
        Hp = 0;
    }

    public void LoseLife()
    {
        Lives--;
        Hp = MaxHp;
        hurtCooldown = hurtCooldownDuration;
    }

    public void AddLife() { Lives++; }
    public void AddFireballs(int amount) { FireballAmmo += amount; }
    public void GrantInvincibility(float seconds) { InvincibleTimeLeft = Mathf.Max(InvincibleTimeLeft, seconds); }

    public bool TryUseFireball()
    {
        if (FireballAmmo <= 0) return false;
        FireballAmmo--;
        return true;
    }
}