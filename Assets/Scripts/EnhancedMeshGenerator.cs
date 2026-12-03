using UnityEngine;

// Only job: read Inspector settings, build the pieces (mesh, renderer, HUD, game session),
// and drive them from Start()/Update()/OnGUI(). See GameplaySystems_README.md for how they fit together.
public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    [Tooltip("Needs Enable GPU Instancing. Copies of it are tinted per box kind, so any color works.")]
    public Material material;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    [Tooltip("Player, ground, and random boxes all share this Z so the scene stays on one plane.")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;

    [Header("Ground")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 200f;

    [Header("Gameplay")]
    public GameConfig config = new GameConfig();

    private Mesh mesh;
    private GameSession session;
    private WorldRenderer worldRenderer;
    private GameHud hud;

    void Start()
    {
        SetupCamera();

        mesh = CubeMeshBuilder.Build(width, height, depth);

        Camera cam = cameraFollow.GetComponent<Camera>();
        CameraCuller culler = new CameraCuller(cam, new Vector3(width, height, depth), config.cullDistance);
        worldRenderer = new WorldRenderer(mesh, material, culler);

        hud = new GameHud();
        session = new GameSession(this, cameraFollow);
    }

    void Update()
    {
        session.Tick(Time.deltaTime);

        if (session.RestartRequested)
        {
            session = new GameSession(this, cameraFollow);
        }

        worldRenderer.Draw(session.World, session.Stats.IsInvincible);
    }

    void OnGUI()
    {
        if (session != null) hud.Draw(session);
    }

    void OnDestroy()
    {
        worldRenderer?.Dispose();
        if (mesh != null) Destroy(mesh);
    }

    private void SetupCamera()
    {
        if (cameraFollow != null) return;

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            GameObject cameraObj = new GameObject("PlayerCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            cam.tag = "MainCamera";
        }

        cameraFollow.offset = new Vector3(0, 0, -15);
        cameraFollow.smoothSpeed = 0.1f;
    }

    public void AddRandomBox()
    {
        session.World.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition, config.hazardChance);
    }
}