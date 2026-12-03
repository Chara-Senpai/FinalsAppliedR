using UnityEngine;

// Bookkeeping for one box in BoxWorld: what it is, which matrix slot it uses, and its transform.
public class BoxEntry
{
    public int Id;
    public BoxKind Kind;
    public int MatrixIndex;
    public Vector3 Position;
    public Quaternion Rotation;
    public Vector3 Scale;
}