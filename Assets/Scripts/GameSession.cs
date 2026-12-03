using UnityEngine;

// Only job: build one playthrough (level + player + enemies + fireballs) and run the game rules each frame:
// powerup pickups, damage, instakill, invincibility kills, goal, timer, lives, restart.
public class GameSession
{
    private const float TouchSkin = 0.05f;
    private const float RestGap = 0.01f;
    private const float VoidDepth = 30f;

    public BoxWorld World { get; private set; }
    public PlayerStats Stats { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;
    public float ElapsedTime { get; private set; }
    public bool RestartRequested { get; private set; }
    public float DisplayTime => config.timeLimit > 0f ? Mathf.Max(0f, config.timeLimit - ElapsedTime) : ElapsedTime;

    private readonly EnhancedMeshGenerator settings;
    private readonly GameConfig config;
    private readonly PlayerController player;
    private readonly EnemyManager enemies;
    private readonly FireballManager fireballs;
    private readonly Vector3 playerStart;
    private readonly float groundTop;

    public GameSession(EnhancedMeshGenerator settings, PlayerCameraFollow cameraFollow)
    {
        this.settings = settings;
        config = settings.config;

        CollisionManager.Instance.Clear(); // fresh colliders for every playthrough

        World = new BoxWorld(settings.width, settings.height, settings.depth);
        Stats = new PlayerStats(config.maxHp, config.startingLives, config.hurtCooldown);

        float z = settings.constantZPosition;
        groundTop = settings.groundY + settings.height * 0.5f;
        playerStart = new Vector3(0f, groundTop + 3f, z);
        Vector3 goalPosition = new Vector3(settings.maxX - 5f, groundTop + settings.height + RestGap, z);

        World.Reserve(playerStart);
        World.Reserve(goalPosition);

        World.CreatePlayer(playerStart);
        World.CreateGround(new Vector3(0f, settings.groundY, z), settings.groundWidth, settings.groundDepth);
        World.CreateBox(BoxKind.Goal, goalPosition, Quaternion.identity, new Vector3(2f, 2f, 2f));

        player = new PlayerController(World, cameraFollow, playerStart, settings.movementSpeed, settings.gravity, config);
        enemies = new EnemyManager(World, config.enemySpeed, config.enemyPatrolRange);
        fireballs = new FireballManager(World, config.fireballSpeed, config.fireballLifetime);

        BuildObstacles(z);
        BuildEnemies(z);
        BuildPowerups(z);
    }

    public void Tick(float deltaTime)
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartRequested = true;
            return;
        }

        if (State != GameState.Playing) return;

        ElapsedTime += deltaTime;
        Stats.Tick(deltaTime);

        player.Tick(deltaTime);
        HandleFireInput();
        enemies.Tick(deltaTime);
        fireballs.Tick(deltaTime);

        HandlePlayerTouches();

        if (player.Position.y < settings.groundY - VoidDepth) Stats.Kill();
        if (Stats.IsDead) HandleDeath();

        if (State == GameState.Playing && config.timeLimit > 0f && ElapsedTime >= config.timeLimit)
        {
            State = GameState.Lost;
        }
    }


    private void HandleFireInput()
    {
        bool pressed = Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0);
        if (pressed && Stats.TryUseFireball())
        {
            fireballs.Spawn(player.Position, player.Facing);
        }
    }

    private void HandlePlayerTouches()
    {
        CollisionManager.Instance.QueryOverlaps(World.PlayerId, player.Position, TouchSkin, out System.Collections.Generic.List<int> touching);

        foreach (int id in touching)
        {
            if (!World.TryGetEntry(id, out BoxEntry entry)) continue;

            switch (entry.Kind)
            {
                case BoxKind.PowerupFireball:
                    Stats.AddFireballs(config.fireballsPerPickup);
                    World.RemoveBox(id);
                    break;

                case BoxKind.PowerupLife:
                    Stats.AddLife();
                    World.RemoveBox(id);
                    break;

                case BoxKind.PowerupInvincible:
                    Stats.GrantInvincibility(config.invincibilitySeconds);
                    World.RemoveBox(id);
                    break;

                case BoxKind.Goal:
                    State = GameState.Won;
                    return;

                case BoxKind.Enemy:
                    if (Stats.IsInvincible) World.RemoveBox(id);    
                    else Stats.TakeDamage(config.enemyDamage);
                    break;

                case BoxKind.Hazard:
                    if (Stats.IsInvincible) World.RemoveBox(id);
                    else Stats.Kill();                              
                    break;

                case BoxKind.Obstacle:
                    if (Stats.IsInvincible) World.RemoveBox(id);      
                    break;
            }
        }
    }

    private void HandleDeath()
    {
        Stats.LoseLife();
        if (Stats.Lives <= 0)
        {
            State = GameState.Lost;
            return;
        }
        player.Respawn(playerStart);
    }

    private void BuildObstacles(float z)
    {
        Vector2 xRange = new Vector2(settings.minX, settings.maxX);
        Vector2 yRange = new Vector2(Mathf.Max(settings.minY, groundTop + 1f), settings.maxY);

        World.SpawnRandomBoxes(Mathf.Max(0, settings.instanceCount - 2), xRange, yRange, z, config.hazardChance);

        for (int i = 0; i < config.groundObstacleCount; i++)
        {
            Vector3 scale = new Vector3(Random.Range(1f, 3f), Random.Range(1f, 3f), 1f);
            float y = groundTop + scale.y * settings.height * 0.5f + RestGap;

            if (!World.TryFindFreeSpot(xRange, y, z, World.SizeOf(scale), out Vector3 position)) continue;

            BoxKind kind = Random.value < config.hazardChance * 2f ? BoxKind.Hazard : BoxKind.Obstacle;
            World.CreateBox(kind, position, Quaternion.identity, scale);
        }
    }

    private void BuildEnemies(float z)
    {
        Vector2 xRange = new Vector2(settings.minX, settings.maxX);
        Vector3 scale = new Vector3(1.2f, 1.2f, 1f);
        float y = groundTop + scale.y * settings.height * 0.5f + RestGap;

        for (int i = 0; i < config.enemyCount; i++)
        {
            if (World.TryFindFreeSpot(xRange, y, z, World.SizeOf(scale), out Vector3 position))
            {
                enemies.Spawn(position, scale);
            }
        }
    }

    private void BuildPowerups(float z)
    {
        Vector2 xRange = new Vector2(settings.minX, settings.maxX);
        Vector3 scale = Vector3.one * 0.8f;
        BoxKind[] kinds = { BoxKind.PowerupFireball, BoxKind.PowerupLife, BoxKind.PowerupInvincible };

        foreach (BoxKind kind in kinds)
        {
            for (int i = 0; i < config.powerupsPerType; i++)
            {
                float y = groundTop + Random.Range(1f, 4f); // low enough to reach with a jump
                if (World.TryFindFreeSpot(xRange, y, z, World.SizeOf(scale), out Vector3 position))
                {
                    World.CreateBox(kind, position, Quaternion.identity, scale);
                }
            }
        }
    }
}