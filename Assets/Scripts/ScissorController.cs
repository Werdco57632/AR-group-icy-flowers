using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(LineRenderer))]
public class ScissorsController : MonoBehaviour
{
    public Camera gameCamera;
    public Transform cuttingPlane;
    public bool scissorsActive = false;
    public float lineWidth = 0.03f;

    [Header("Testing")]
    public bool keyboardPreview = true;
    public KeyCode previewKey = KeyCode.C;

    private LineRenderer line;
    private Vector3 startPoint;
    private Vector3 endPoint;
    private bool isCutting;
    private int cuttingFinger = -1;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        if (gameCamera == null)
            gameCamera = Camera.main;

        line.useWorldSpace = true;
        line.positionCount = 0;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.startColor = Color.red;
        line.endColor = Color.red;
    }

    public void ActivateScissors()
    {
        if (Time.timeScale <= 0f || scissorsActive)
            return;

        scissorsActive = true;

        Debug.Log("SCISSORS ACTIVATED!");
    }

    public void DeactivateScissors()
    {
        scissorsActive = false;
        ClearCut();
    }

    void Update()
    {
        if (Time.timeScale <= 0f)
        {
            ClearCut();
            return;
        }

        if (keyboardPreview && Input.GetKeyDown(previewKey))
            ActivateScissors();

        if (!scissorsActive)
        {
            ClearCut();
            return;
        }

        // Android touchscreen input
        if (Input.touchCount > 0)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    if (isCutting)
                        continue;

                    if (EventSystem.current != null &&
                        EventSystem.current.IsPointerOverGameObject(
                            touch.fingerId))
                        continue;

                    StartCut(touch.position);

                    if (isCutting)
                        cuttingFinger = touch.fingerId;
                }

                if (touch.fingerId != cuttingFinger)
                    continue;

                switch (touch.phase)
                {
                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        UpdateCut(touch.position);
                        break;

                    case TouchPhase.Ended:
                        EndCut(touch.position);
                        break;

                    case TouchPhase.Canceled:
                        ClearCut();
                        break;
                }
            }

            return;
        }

        // Mouse input for Unity Editor
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current == null ||
                !EventSystem.current.IsPointerOverGameObject())
            {
                StartCut(Input.mousePosition);
            }
        }

        if (Input.GetMouseButton(0))
            UpdateCut(Input.mousePosition);

        if (Input.GetMouseButtonUp(0))
            EndCut(Input.mousePosition);
    }

    bool GetWorldPoint(Vector2 screenPosition, out Vector3 point)
    {
        Vector3 normal = cuttingPlane != null
            ? cuttingPlane.forward : Vector3.forward;

        Vector3 origin = cuttingPlane != null
            ? cuttingPlane.position : Vector3.zero;

        Plane plane = new Plane(normal, origin);
        Ray ray = gameCamera.ScreenPointToRay(screenPosition);

        if (plane.Raycast(ray, out float distance))
        {
            point = ray.GetPoint(distance);
            return true;
        }

        point = Vector3.zero;
        return false;
    }

    void StartCut(Vector2 screenPosition)
    {
        if (!GetWorldPoint(screenPosition, out startPoint))
            return;

        isCutting = true;
        endPoint = startPoint;

        line.positionCount = 2;
        line.SetPosition(0, startPoint);
        line.SetPosition(1, endPoint);
    }

    void UpdateCut(Vector2 screenPosition)
    {
        if (!isCutting)
            return;

        if (GetWorldPoint(screenPosition, out Vector3 point))
        {
            endPoint = point;
            line.SetPosition(1, endPoint);
        }
    }

    bool DetectBreakableObjects()
    {
        bool successfulCut = false;

        RaycastHit2D[] hits =
            Physics2D.LinecastAll(startPoint, endPoint);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            if (!hit.collider.CompareTag("breakable"))
                continue;

            Collider2D col = hit.collider;

            // Swipe must begin and end outside the obstacle.
            if (col.OverlapPoint(startPoint) ||
                col.OverlapPoint(endPoint))
                continue;

            if (SpriteSlicer.Slice(
                col.gameObject, startPoint, endPoint))
            {
                successfulCut = true;
            }
        }

        return successfulCut;
    }

    void EndCut(Vector2 screenPosition)
    {
        if (!isCutting)
            return;

        UpdateCut(screenPosition);

        bool successfulCut = DetectBreakableObjects();

        ClearCut();

        if (successfulCut)
        {
            DeactivateScissors();
            Debug.Log("SNIP SNIP!");
        }
    }

    void ClearCut()
    {
        isCutting = false;
        cuttingFinger = -1;

        if (line != null)
            line.positionCount = 0;
    }

    void OnDisable()
    {
        DeactivateScissors();
    }
}