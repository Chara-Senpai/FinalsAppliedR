using System.Collections.Generic;
using UnityEngine;

// Only job: spawn fireballs and fly them in a straight line (no gravity, no steering).
// A fireball dies when it hits a solid/hazard, kills any enemy it touches, and expires after its lifetime.
public class FireballManager
{
    private const float Size = 0.4f;

    private class Fireball
    {
        public int Id;
        public Vector3 Position;
        public float Direction;
        public float TimeLeft;
    }

    private readonly BoxWorld world;
    private readonly float speed;
    private readonly float lifetime;
    private readonly List<Fireball> active = new List<Fireball>();

    public FireballManager(BoxWorld world, float speed, float lifetime)
    {
        this.world = world;
        this.speed = speed;
        this.lifetime = lifetime;
    }

    public void Spawn(Vector3 origin, float direction)
    {
        Vector3 position = origin + Vector3.right * (direction * 0.9f); // start just in front of the player
        int id = world.CreateBox(BoxKind.Fireball, position, Quaternion.identity, Vector3.one * Size);
        active.Add(new Fireball { Id = id, Position = position, Direction = direction, TimeLeft = lifetime });
    }

    public void Tick(float deltaTime)
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            Fireball fireball = active[i];

            fireball.Position.x += fireball.Direction * speed * deltaTime; // straight line along X
            fireball.TimeLeft -= deltaTime;
            world.MoveBox(fireball.Id, fireball.Position);

            bool spent = fireball.TimeLeft <= 0f;

            CollisionManager.Instance.QueryOverlaps(fireball.Id, fireball.Position, 0f, out List<int> hits);
            foreach (int id in hits)
            {
                if (!world.TryGetEntry(id, out BoxEntry entry)) continue;

                if (entry.Kind == BoxKind.Enemy)
                {
                    world.RemoveBox(id);
                    spent = true;
                }
                else if (entry.Kind == BoxKind.Ground || entry.Kind == BoxKind.Obstacle || entry.Kind == BoxKind.Hazard)
                {
                    spent = true;
                }
            }

            if (spent)
            {
                world.RemoveBox(fireball.Id);
                active.RemoveAt(i);
            }
        }
    }
}