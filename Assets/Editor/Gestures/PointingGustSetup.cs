using IcyFlowers.Gestures;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PointingGustSetup
{
    const string WindPath = "Assets/Sprites/miscellanous/wind.png";

    [MenuItem("Tools/Gestures/Add Pointing Gust to Current Player")]
    public static void InstallCurrentScene()
    {
        var player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player == null) throw new System.InvalidOperationException("This scene needs a PlayerMovement with a Rigidbody.");
        Install(player.gameObject, Object.FindFirstObjectByType<HandGestures>());
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    static void Install(GameObject player, HandGestures gestures)
    {
        var gust = player.GetComponent<UpwardGust>() ?? Undo.AddComponent<UpwardGust>(player);
        gust.SetWindSprite(AssetDatabase.LoadAssetAtPath<Sprite>(WindPath));
        gust.SetKeyboardPreview(false);
        var binding = player.GetComponent<PointingGustBinding>() ?? Undo.AddComponent<PointingGustBinding>(player);
        binding.Configure(gestures);
        EditorUtility.SetDirty(gust);
        EditorUtility.SetDirty(binding);
    }

    // Explicit command; does not change scenes simply because scripts are imported.
    public static void InstallPublishedScenes()
    {
        foreach (string path in new[] { "Assets/Scenes/HandTrackingTest.unity", "Assets/Scenes/Level1_Village.unity" })
        {
            EditorSceneManager.OpenScene(path);
            InstallCurrentScene();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }
    }

    [MenuItem("Tools/Gestures/Create Pointing Gust Playground")]
    public static void CreatePlayground()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        // Copy the working recognition scene so its camera/bridge/landmarker references stay intact.
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/HandTrackingTest.unity");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PointingGustDemo.unity");
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.GetComponent<PlayerMovement>() != null || root.GetComponent<CameraFollow>() != null ||
                root.GetComponent<deathzone>() != null || root.name.StartsWith("ground"))
                Object.DestroyImmediate(root);
        }
        var preview = Object.FindFirstObjectByType<VuforiaCameraPreview>();
        if (preview != null && preview.preview != null)
        {
            var rect = preview.preview.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1,0);
            rect.anchoredPosition = new Vector2(-16,16);
            rect.sizeDelta = new Vector2(200,112.5f);
            var aspect = preview.preview.GetComponent<UnityEngine.UI.AspectRatioFitter>();
            if (aspect != null) aspect.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.WidthControlsHeight;
            preview.preview.raycastTarget = false;
        }
        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(2, 3.2f, -14);
        var camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true; camera.orthographicSize = 7;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.31f, .76f, .93f);
        Platform("Start here", new Vector3(0,-.5f,0), new Vector3(9,1,2));
        Platform("Gust landing", new Vector3(6,4,0), new Vector3(5,1,2));
        Platform("Higher landing", new Vector3(12,6.5f,0), new Vector3(4,1,2));

        var player = new GameObject("Player", typeof(Rigidbody), typeof(CapsuleCollider));
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1.1f, 0);
        player.GetComponent<CapsuleCollider>().radius = .35f;
        var rb = player.GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var visual = new GameObject("Character", typeof(SpriteRenderer), typeof(Animator));
        visual.transform.SetParent(player.transform, false);
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/characters/Player_Idle.png");
        visual.GetComponent<SpriteRenderer>().sprite = sprite;
        if (sprite != null) visual.transform.localScale = Vector3.one * (1.6f / sprite.bounds.size.y);
        var animator = visual.GetComponent<Animator>();
        animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Sprites/characters/charaVisual.controller");
        player.AddComponent<PlayerMovement>().animator = animator;
        player.AddComponent<PlayerRespawn>();
        var follow = cameraObject.AddComponent<CameraFollow>();
        follow.player = player.transform; follow.offset = new Vector3(2, 3, -14);
        var perish = player.AddComponent<playerPerish>();
        perish.animator = animator; perish.cameraFollow = follow;
        Install(player, Object.FindFirstObjectByType<HandGestures>());
        var deathZone = new GameObject("Death zone", typeof(BoxCollider), typeof(deathzone));
        deathZone.transform.position = new Vector3(0,-7,0);
        deathZone.GetComponent<BoxCollider>().size = new Vector3(200,1,5);
        deathZone.GetComponent<BoxCollider>().isTrigger = true;
        Label("Point your index finger UP to summon the wind", new Vector3(-5,8.7f,0), .095f);
        Label("Curl your other fingers. Lower your hand to try again.", new Vector3(-4.5f,7.7f,0), .08f);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/PointingGustDemo.unity");
        AssetDatabase.SaveAssets();
    }

    static void Label(string text, Vector3 position, float size)
    {
        var go = new GameObject(text, typeof(TextMesh)); go.transform.position = position;
        var label = go.GetComponent<TextMesh>();
        label.text = text; label.fontSize = 48; label.characterSize = size;
        label.color = new Color(.08f,.22f,.14f);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        go.GetComponent<MeshRenderer>().sharedMaterial = label.font.material;
    }
    static void Platform(string name, Vector3 position, Vector3 scale)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name; go.transform.position = position; go.transform.localScale = scale;
        var material = new Material(Shader.Find("Sprites/Default")); material.color = new Color(.36f,.66f,.08f);
        string assetPath = "Assets/materials/GustPlatform.mat";
        var saved = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
        if (saved == null) { AssetDatabase.CreateAsset(material, assetPath); saved = material; }
        else Object.DestroyImmediate(material);
        go.GetComponent<MeshRenderer>().sharedMaterial = saved;
    }
}
