using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public static class ChaseGameSetup
{
    static readonly (Vector3 pos, Vector3 scale)[] ObstacleLayout =
    {
        (new Vector3(3f, 1f, -3f),   new Vector3(2f, 2f, 2f)),
        (new Vector3(-4f, 1f, 4f),   new Vector3(2f, 2f, 2f)),
        (new Vector3(-7f, 1f, -5f),  new Vector3(4f, 2f, 1f)),
        (new Vector3(8f, 1f, -8f),   new Vector3(1f, 2f, 5f)),
        (new Vector3(-2f, 1f, 10f),  new Vector3(3f, 2f, 1.5f)),
        (new Vector3(10f, 1f, 2f),   new Vector3(1.5f, 2f, 3f)),
        (new Vector3(0f, 1f, -10f),  new Vector3(4f, 2f, 1f)),
    };

    [MenuItem("Tools/Chase Game/Setup Scene")]
    public static void SetupScene()
    {
        // Ground
        var ground = GameObject.Find("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
        }
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(4f, 1f, 4f);

        // Obstacles
        var obstaclesRoot = GameObject.Find("Obstacles");
        if (obstaclesRoot != null) Object.DestroyImmediate(obstaclesRoot);
        obstaclesRoot = new GameObject("Obstacles");

        for (int i = 0; i < ObstacleLayout.Length; i++)
        {
            var (pos, scale) = ObstacleLayout[i];
            var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = $"Obstacle_{i}";
            obstacle.transform.SetParent(obstaclesRoot.transform);
            obstacle.transform.position = pos;
            obstacle.transform.localScale = scale;
            SetMaterialColor(obstacle, new Color(0.45f, 0.4f, 0.35f));
        }

        // Player - always rebuild fresh so leftover objects from a previous setup
        // shape (e.g. one with a model child instead of a primitive mesh) can't linger.
        var existingPlayer = GameObject.FindGameObjectWithTag("Player");
        if (existingPlayer != null) Object.DestroyImmediate(existingPlayer);

        var playerGO = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        playerGO.name = "Player";
        Object.DestroyImmediate(playerGO.GetComponent<CapsuleCollider>());
        playerGO.AddComponent<CharacterController>();
        playerGO.AddComponent<PlayerController>();
        playerGO.tag = "Player";
        playerGO.transform.position = new Vector3(0f, 1f, 0f);
        SetMaterialColor(playerGO, new Color(0.2f, 0.5f, 1f));

        // Enemy - same rebuild-fresh approach
        var existingEnemy = GameObject.Find("Enemy");
        if (existingEnemy != null) Object.DestroyImmediate(existingEnemy);

        var enemyGO = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        enemyGO.name = "Enemy";
        enemyGO.AddComponent<EnemyChaser>(); // RequireComponent adds NavMeshAgent too
        enemyGO.transform.position = new Vector3(6f, 1f, 6f);
        SetMaterialColor(enemyGO, new Color(1f, 0.2f, 0.2f));

        var agent = enemyGO.GetComponent<NavMeshAgent>();
        agent.radius = 0.5f;
        agent.height = 2f;
        agent.speed = 4f;
        agent.acceleration = 12f;
        agent.stoppingDistance = 0f;

        // Bake NavMesh so the enemy paths around obstacles instead of clipping through
        var surfaceGO = GameObject.Find("NavMeshSurface");
        if (surfaceGO == null) surfaceGO = new GameObject("NavMeshSurface");
        var surface = surfaceGO.GetComponent<NavMeshSurface>();
        if (surface == null) surface = surfaceGO.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.BuildNavMesh();

        if (NavMesh.SamplePosition(enemyGO.transform.position, out var hit, 5f, NavMesh.AllAreas))
        {
            enemyGO.transform.position = hit.position;
        }
        agent.Warp(enemyGO.transform.position);

        // Camera
        var cam = Camera.main;
        if (cam == null)
        {
            var camGO = new GameObject("Main Camera");
            cam = camGO.AddComponent<Camera>();
            camGO.tag = "MainCamera";
        }
        var follow = cam.GetComponent<CameraFollow>();
        if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = playerGO.transform;

        // Canvas + UI
        var canvasGO = GameObject.Find("HUD Canvas");
        Canvas canvas;
        if (canvasGO == null)
        {
            canvasGO = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        else
        {
            canvas = canvasGO.GetComponent<Canvas>();
        }

        Text timerText = FindOrCreateText(canvasGO.transform, "TimerText", new Vector2(0f, 1f), new Vector2(20f, -20f), TextAnchor.UpperLeft, 28);
        Text messageText = FindOrCreateText(canvasGO.transform, "MessageText", new Vector2(0.5f, 0.5f), Vector2.zero, TextAnchor.MiddleCenter, 40);

        // Game Manager
        var gmGO = GameObject.Find("GameManager");
        if (gmGO == null)
        {
            gmGO = new GameObject("GameManager");
            gmGO.AddComponent<GameManager>();
        }
        var gm = gmGO.GetComponent<GameManager>();
        gm.timerText = timerText;
        gm.messageText = messageText;

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Chase game scene set up. Press Play, move with WASD/Arrow Keys, hide behind obstacles to break line of sight, avoid the red enemy. Press R to restart after being caught.");
    }

    static Text FindOrCreateText(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, TextAnchor alignment, int fontSize)
    {
        var existing = parent.Find(name);
        GameObject go;
        if (existing == null)
        {
            go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
        }
        else
        {
            go = existing.gameObject;
        }

        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = new Vector2(400f, 100f);

        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.text = name == "TimerText" ? "Survived: 0.0s" : "";

        return text;
    }

    static void SetMaterialColor(GameObject go, Color color)
    {
        var renderer = go.GetComponent<Renderer>();
        if (renderer == null) return;
        var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var mat = new Material(shader);
        mat.color = color;
        renderer.sharedMaterial = mat;
    }
}
