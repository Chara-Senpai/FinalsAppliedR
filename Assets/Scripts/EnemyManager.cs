using System.Collections.Generic;
using UnityEngine;

// Only job: move enemies left/right. They turn around at the end of their patrol range or when they hit a solid box.
// Enemies killed elsewhere (fireball, invincible player) are noticed via world.IsAlive and dropped from the list.
public class EnemyManager
{
    private class Enemy
    {
        public int Id;
        public Vector3 Position;
        public float Direction;
        public float StartX;
    }

    private readonly BoxWorld world;
    private readonly float speed;
    private readonly float patrolRange;
    private readonly List<Enemy> active = new List<Enemy>();

    public EnemyManager(BoxWorld world, float speed, float patrolRange)
    {
        this.world = world;
        this.speed = speed;
        this.patrolRange = patrolRange;
    }

    public void Spawn(Vector3 position, Vector3 scale)
    {
        int id = world.CreateBox(BoxKind.Enemy, position, Quaternion.identity, scale);
        active.Add(new Enemy
        {
            Id = id,
            Position = position,
            Direction = Random.value < 0.5f ? -1f : 1f,
            StartX = position.x
        });
    }

    public void Tick(float deltaTime)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Enemy enemy = active[i];
            if (!world.IsAlive(enemy.Id))
            {
                active.RemoveAt(i);
                continue;
            }

            Vector3 target = enemy.Position;
            target.x += enemy.Direction * speed * deltaTime;

            bool outOfRange = Mathf.Abs(target.x - enemy.StartX) > patrolRange;
            bool blocked = CollisionManager.Instance.CheckCollision(enemy.Id, target, out _);

            if (outOfRange || blocked)
            {
                enemy.Direction = -enemy.Direction;
            }
            else
            {
                enemy.Position = target;
                world.MoveBox(enemy.Id, target);
            }
        }
    }
}