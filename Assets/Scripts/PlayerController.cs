using UnityEngine;

// Only job: read input, apply gravity/jump, and move the player against CollisionManager.
public class PlayerController
{
    private const float GroundProbe = 0.1f; // how far below the feet we look for ground

    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;
    private readonly float speed;
    private readonly float gravity;
    private readonly GameConfig config;

    private Vector3 position;
    private Vector3 velocity;
    private bool isGrounded;

    public Vector3 Position => position;
    public int Facing { get; private set; } = 1;

    public PlayerController(BoxWorld world, PlayerCameraFollow cameraFollow, Vector3 startPosition, float speed, float gravity, GameConfig config)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;
        this.config = config;
        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        HandleJump();
        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);
        UpdateGrounded();

        world.MovePlayer(position);
        cameraFollow?.SetPlayerPosition(position);
    }

    public void Respawn(Vector3 startPosition)
    {
        position = startPosition;
        velocity = Vector3.zero;
        isGrounded = false;
        world.MovePlayer(position);
        cameraFollow?.SetPlayerPosition(position);
    }

    private void HandleJump()
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = config.jumpSpeed;
            isGrounded = false;
        }
    }

    private void ApplyGravity(float deltaTime)
    {
        if (isGrounded && velocity.y <= 0f)
        {
            velocity.y = 0f;
            return;
        }

        float scale = velocity.y > 0f ? 1f : config.fallGravityScale;
        velocity.y -= gravity * scale * deltaTime;
        velocity.y = Mathf.Max(velocity.y, -config.maxFallSpeed);
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0;
        if (Input.GetKey(KeyCode.A)) input -= 1;
        if (Input.GetKey(KeyCode.D)) input += 1;
        if (input != 0) Facing = (int)input;

        float currentSpeed = isGrounded ? speed : speed * config.airSpeedMultiplier;

        Vector3 target = position;
        target.x += input * currentSpeed * deltaTime;

        if (!IsBlocked(target))
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        if (velocity.y == 0f) return;

        Vector3 target = position;
        target.y += velocity.y * deltaTime;

        if (IsBlocked(target))
        {
            velocity.y = 0;
        }
        else
        {
            position.y = target.y;
        }
    }

    private void UpdateGrounded()
    {
        isGrounded = velocity.y <= 0f && IsBlocked(position + Vector3.down * GroundProbe);
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        return CollisionManager.Instance.CheckCollision(world.PlayerId, proposedPosition, out _);
    }
}