using System.Collections.Generic;
using UnityEngine;

// Only job: draw every kind of box with its own color (one InstancedBoxRenderer + material per kind),
// after CameraCuller has zeroed the scale of anything off-screen.
public class WorldRenderer
{
    private readonly Dictionary<BoxKind, InstancedBoxRenderer> renderers = new Dictionary<BoxKind, InstancedBoxRenderer>();
    private readonly InstancedBoxRenderer invincibleRenderer;
    private readonly List<Material> createdMaterials = new List<Material>();
    private readonly CameraCuller culler;

    public WorldRenderer(Mesh mesh, Material baseMaterial, CameraCuller culler)
    {
        this.culler = culler;

        foreach (BoxKind kind in System.Enum.GetValues(typeof(BoxKind)))
        {
            renderers[kind] = new InstancedBoxRenderer(mesh, Tinted(baseMaterial, ColorFor(kind)));
        }
        invincibleRenderer = new InstancedBoxRenderer(mesh, Tinted(baseMaterial, Color.white));
    }

    public void Draw(BoxWorld world, bool playerInvincible)
    {
        bool flash = playerInvincible && ((int)(Time.time * 8f) % 2 == 0);

        foreach (var pair in renderers)
        {
            List<Matrix4x4> visible = culler.Cull(world.GetMatrices(pair.Key));
            InstancedBoxRenderer target = (pair.Key == BoxKind.Player && flash) ? invincibleRenderer : pair.Value;
            target.Render(visible);
        }
    }

    public void Dispose()
    {
        foreach (Material material in createdMaterials)
        {
            Object.Destroy(material);
        }
        createdMaterials.Clear();
    }

    private Material Tinted(Material baseMaterial, Color color)
    {
        Material material = new Material(baseMaterial);
        material.enableInstancing = true;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        createdMaterials.Add(material);
        return material;
    }

    private static Color ColorFor(BoxKind kind)
    {
        switch (kind)
        {
            case BoxKind.Player:            return new Color(0.2f, 0.6f, 1f);
            case BoxKind.Ground:            return new Color(0.25f, 0.25f, 0.3f);
            case BoxKind.Obstacle:          return new Color(0.55f, 0.45f, 0.35f);
            case BoxKind.Hazard:            return new Color(0.9f, 0.1f, 0.1f);
            case BoxKind.Enemy:             return new Color(0.7f, 0.2f, 0.9f);
            case BoxKind.PowerupFireball:   return new Color(1f, 0.55f, 0f);
            case BoxKind.PowerupLife:       return new Color(0.2f, 0.9f, 0.3f);
            case BoxKind.PowerupInvincible: return new Color(1f, 0.9f, 0.2f);
            case BoxKind.Goal:              return new Color(0.1f, 1f, 0.9f);
            case BoxKind.Fireball:          return new Color(1f, 0.3f, 0f);
            default:                        return Color.white;
        }
    }
}