using System.Collections.Generic;
using UnityEngine;
public class CameraCuller
{
    private readonly Camera camera;
    private readonly Vector3 meshSize;
    private readonly float maxDistance;
    private readonly List<Matrix4x4> result = new List<Matrix4x4>();

    public CameraCuller(Camera camera, Vector3 meshSize, float maxDistance)
    {
        this.camera = camera;
        this.meshSize = meshSize;
        this.maxDistance = maxDistance;
    }

    public List<Matrix4x4> Cull(List<Matrix4x4> source)
    {
        result.Clear();

        if (camera == null)
        {
            result.AddRange(source);
            return result;
        }

        Transform cam = camera.transform;
        Vector3 origin = cam.position;
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        Vector3 up = cam.up;

        bool ortho = camera.orthographic;
        float slopeV = ortho ? 0f : Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float slopeH = slopeV * camera.aspect;
        float extentV = ortho ? camera.orthographicSize : 0f;
        float extentH = extentV * camera.aspect;
        float normV = Mathf.Sqrt(1f + slopeV * slopeV);
        float normH = Mathf.Sqrt(1f + slopeH * slopeH);
        float near = camera.nearClipPlane;

        for (int i = 0; i < source.Count; i++)
        {
            Matrix4x4 m = source[i];
            Vector3 position = m.GetPosition();
            Vector3 toBox = position - origin;

            float z = Vector3.Dot(toBox, forward);
            float x = Vector3.Dot(toBox, right);
            float y = Vector3.Dot(toBox, up);
            float r = Radius(m);

            bool visible =
                z + r >= near &&
                z - r <= maxDistance &&
                Mathf.Abs(x) <= z * slopeH + extentH + r * normH &&
                Mathf.Abs(y) <= z * slopeV + extentV + r * normV;

            result.Add(visible ? m : Matrix4x4.TRS(position, Quaternion.identity, Vector3.zero));
        }

        return result;
    }

    private float Radius(Matrix4x4 m)
    {
        Vector3 size = new Vector3(
            m.GetColumn(0).magnitude * meshSize.x,
            m.GetColumn(1).magnitude * meshSize.y,
            m.GetColumn(2).magnitude * meshSize.z);
        return size.magnitude * 0.5f;
    }
}