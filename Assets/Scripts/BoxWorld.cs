using System.Collections.Generic;
using UnityEngine;

// Only job: create and hold every box in the world, keeping each one's render matrix
// and CollisionManager entry in sync. Matrices are stored PER KIND so each kind can have its own color.
public class BoxWorld
{
    private const float ReserveRadius = 6f;

    public int PlayerId { get; private set; } = -1;

    private readonly float width;
    private readonly float height;
    private readonly float depth;

    private readonly Dictionary<BoxKind, List<Matrix4x4>> matricesByKind = new Dictionary<BoxKind, List<Matrix4x4>>();
    private readonly Dictionary<BoxKind, Stack<int>> freeSlots = new Dictionary<BoxKind, Stack<int>>();
    private readonly Dictionary<int, BoxEntry> entries = new Dictionary<int, BoxEntry>();
    private readonly List<Vector3> reservedPoints = new List<Vector3>();

    public BoxWorld(float width, float height, float depth)
    {
        this.width = width;
        this.height = height;
        this.depth = depth;

        foreach (BoxKind kind in System.Enum.GetValues(typeof(BoxKind)))
        {
            matricesByKind[kind] = new List<Matrix4x4>();
            freeSlots[kind] = new Stack<int>();
        }
    }

    public List<Matrix4x4> GetMatrices(BoxKind kind) => matricesByKind[kind];

    public bool TryGetEntry(int id, out BoxEntry entry) => entries.TryGetValue(id, out entry);

    public bool IsAlive(int id) => entries.ContainsKey(id);

    public Vector3 SizeOf(Vector3 scale) => new Vector3(width * scale.x, height * scale.y, depth * scale.z);

    public void CreatePlayer(Vector3 position)
    {
        PlayerId = CreateBox(BoxKind.Player, position, Quaternion.identity, Vector3.one);
    }

    public void CreateGround(Vector3 position, float groundWidth, float groundDepth)
    {
        CreateBox(BoxKind.Ground, position, Quaternion.identity, new Vector3(groundWidth, 1f, groundDepth));
    }

    public void SpawnRandomBoxes(int count, Vector2 xRange, Vector2 yRange, float z, float hazardChance)
    {
        for (int i = 0; i < count; i++)
        {
            AddRandomBox(xRange, yRange, z, hazardChance);
        }
    }

    public int AddRandomBox(Vector2 xRange, Vector2 yRange, float z, float hazardChance = 0.15f)
    {
        Vector3 position = Vector3.zero;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            position = new Vector3(Random.Range(xRange.x, xRange.y), Random.Range(yRange.x, yRange.y), z);
            if (!IsReserved(position)) break;
        }

        Quaternion rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
        Vector3 scale = new Vector3(Random.Range(0.5f, 3f), Random.Range(0.5f, 3f), Random.Range(0.5f, 3f));
        BoxKind kind = Random.value < hazardChance ? BoxKind.Hazard : BoxKind.Obstacle;
        return CreateBox(kind, position, rotation, scale);
    }

    public int CreateBox(BoxKind kind, Vector3 position, Quaternion rotation, Vector3 scale)
    {
        int id = CollisionManager.Instance.RegisterCollider(
            position, ColliderSize(rotation, scale), kind == BoxKind.Player, IsTrigger(kind));

        Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);
        List<Matrix4x4> list = matricesByKind[kind];
        int slot;
        if (freeSlots[kind].Count > 0)
        {
            slot = freeSlots[kind].Pop();
            list[slot] = matrix;
        }
        else
        {
            list.Add(matrix);
            slot = list.Count - 1;
        }

        entries[id] = new BoxEntry { Id = id, Kind = kind, MatrixIndex = slot, Position = position, Rotation = rotation, Scale = scale };
        CollisionManager.Instance.UpdateMatrix(id, matrix);
        return id;
    }

    public void Reserve(Vector3 point)
    {
        reservedPoints.Add(point);
    }

    public bool TryFindFreeSpot(Vector2 xRange, float y, float z, Vector3 size, out Vector3 position)
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            position = new Vector3(Random.Range(xRange.x, xRange.y), y, z);
            if (!IsReserved(position) && !CollisionManager.Instance.IsAreaBlocked(position, size))
            {
                return true;
            }
        }
        position = Vector3.zero;
        return false;
    }

    public void MovePlayer(Vector3 position)
    {
        MoveBox(PlayerId, position);
    }

    public void MoveBox(int id, Vector3 position)
    {
        if (!entries.TryGetValue(id, out BoxEntry entry)) return;

        entry.Position = position;
        Matrix4x4 matrix = Matrix4x4.TRS(position, entry.Rotation, entry.Scale);
        matricesByKind[entry.Kind][entry.MatrixIndex] = matrix;
        CollisionManager.Instance.UpdateCollider(id, position, ColliderSize(entry.Rotation, entry.Scale));
        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }
    public void RemoveBox(int id)
    {
        if (!entries.TryGetValue(id, out BoxEntry entry)) return;

        matricesByKind[entry.Kind][entry.MatrixIndex] = Matrix4x4.TRS(entry.Position, Quaternion.identity, Vector3.zero);
        freeSlots[entry.Kind].Push(entry.MatrixIndex);
        CollisionManager.Instance.RemoveCollider(id);
        entries.Remove(id);
    }

    private static bool IsTrigger(BoxKind kind)
    {
        return kind != BoxKind.Ground && kind != BoxKind.Obstacle;
    }

    private Vector3 ColliderSize(Quaternion rotation, Vector3 scale)
    {
        Vector3 size = SizeOf(scale);
        float angle = rotation.eulerAngles.z * Mathf.Deg2Rad;
        float cos = Mathf.Abs(Mathf.Cos(angle));
        float sin = Mathf.Abs(Mathf.Sin(angle));
        return new Vector3(size.x * cos + size.y * sin, size.x * sin + size.y * cos, size.z);
    }

    private bool IsReserved(Vector3 position)
    {
        foreach (Vector3 point in reservedPoints)
        {
            if (Vector2.Distance(position, point) < ReserveRadius) return true;
        }
        return false;
    }
}