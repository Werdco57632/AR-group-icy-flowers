using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// The AR camera supplies recognition frames; a separate camera presents the game.
// Keep Vuforia's runtime-created background/emulator objects out of the demo view.
public sealed class GustDemoView : MonoBehaviour
{
    const int DemoLayer = 30;
    Camera gameCamera, trackingCamera;
    VuforiaCameraPreview preview;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        SceneManager.sceneLoaded += SceneLoaded;
        Install(SceneManager.GetActiveScene());
    }
    static void SceneLoaded(Scene scene, LoadSceneMode mode) { Install(scene); }
    static void Install(Scene scene)
    {
        if (scene.name != "PointingGustDemo") return;
        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Main Camera" && root.GetComponent<GustDemoView>() == null)
                root.AddComponent<GustDemoView>();
    }
    void Awake()
    {
        gameCamera = GetComponent<Camera>();
        foreach (var camera in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            if (camera.name == "ARCamera") trackingCamera = camera;
        preview = FindFirstObjectByType<VuforiaCameraPreview>();
        foreach (var root in gameObject.scene.GetRootGameObjects())
            if (root.name == "Player" || root.name == "Start here" || root.name == "Gust landing" ||
                root.name == "Higher landing" || root.GetComponent<TextMesh>() != null)
                SetLayer(root.transform);
        Configure();
    }
    static void SetLayer(Transform root)
    {
        root.gameObject.layer = DemoLayer;
        foreach (Transform child in root) SetLayer(child);
    }
    void LateUpdate() { Configure(); }
    void Configure()
    {
        if (gameCamera == null) return;
        gameCamera.depth = 100;
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        gameCamera.cullingMask = 1 << DemoLayer;
        if (trackingCamera != null)
        {
            trackingCamera.depth = -100;
            foreach (var video in FindObjectsByType<VideoPlayer>(FindObjectsSortMode.None))
                if (video.targetCamera == gameCamera &&
                    (video.renderMode == VideoRenderMode.CameraNearPlane || video.renderMode == VideoRenderMode.CameraFarPlane))
                    video.targetCamera = trackingCamera;
        }
        if (preview == null || preview.preview == null) return;
        var image = preview.preview;
        var aspect = image.GetComponent<UnityEngine.UI.AspectRatioFitter>();
        if (aspect != null) aspect.aspectMode = UnityEngine.UI.AspectRatioFitter.AspectMode.None;
        var rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0,1);
        rect.anchoredPosition = new Vector2(16,-16);
        float ratio = preview.cameraBridge != null && preview.cameraBridge.CameraTexture != null
            ? (float)preview.cameraBridge.CameraTexture.width / preview.cameraBridge.CameraTexture.height : 16f/9f;
        rect.sizeDelta = new Vector2(260,260/ratio);
        image.raycastTarget = false;
    }
}
