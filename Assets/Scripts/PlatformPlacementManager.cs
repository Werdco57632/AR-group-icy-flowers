using UnityEngine;
using UnityEngine.EventSystems;

public class PlatformPlacementManager : MonoBehaviour
{
    [Header("Hand Gesture")]
    public bool isOpenHand = false;
    private bool wasOpenHand = false;

    [Header("Testing")]
    public bool keyboardPreview = true;
    public KeyCode previewKey = KeyCode.H;

    [Header("Platform Settings")]
    public GameObject platformPrefab;
    public int platformCount = 3;

    [Header("Spawn Position")]
    public Transform player;
    public Vector3 spawnOffset = new Vector3(0f, 2f, 0f);

    [Header("Dragging")]
    public Camera gameCamera;

    [Header("Rotation")]
    public float rotationAmount = 15f;
    public float rotationSpeed = 90f;

    private bool rotatingLeft = false;
    private bool rotatingRight = false;

    [Header("Rotation UI")]
    public RectTransform rotationUI;
    public Vector3 rotationUIOffset = Vector3.zero;

    [Header("Placement Buttons")]
    public GameObject confirmButton;
    public GameObject cancelButton;

    private GameObject previewPlatform;
    private bool isPlacingPlatform = false;
    private bool isDragging = false;

    private Vector3 dragOffset;
    private float previousTimeScale = 1f;

    void Start()
    {
        HidePlacementUI();

        if (player == null)
        {
            PlayerMovement movement =
                FindFirstObjectByType<PlayerMovement>();

            if (movement != null)
                player = movement.transform;
        }

        if (gameCamera == null)
            gameCamera = Camera.main;
    }

    void Update()
    {
        // Keyboard testing
        if (keyboardPreview && Input.GetKeyDown(previewKey))
        {
            OnOpenHandDetected();
        }

        // Manual gesture testing in the Inspector
        if (isOpenHand && !wasOpenHand)
        {
            OnOpenHandDetected();
        }

        wasOpenHand = isOpenHand;

        if (isPlacingPlatform && previewPlatform != null)
        {
            HandleDragging();
            HandleRotation();
            UpdateRotationUI();
        }
    }

    public void OnOpenHandDetected()
    {
        if (!isActiveAndEnabled ||
            isPlacingPlatform ||
            Time.timeScale <= 0f)
            return;

        if (platformCount > 0)
        {
            StartPlacement();
        }
        else if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayGestureUnavailable();
        }
    }

    void StartPlacement()
    {
        if (platformPrefab == null)
        {
            Debug.LogWarning("Platform prefab is missing!");
            return;
        }

        if (player == null)
        {
            Debug.LogWarning("Player reference is missing!");
            return;
        }

        isPlacingPlatform = true;
        isDragging = false;
        rotatingLeft = false;
        rotatingRight = false;

        // Pause gameplay
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Spawn relative to the player's current position
        Vector3 spawnPosition = player.position + spawnOffset;
        spawnPosition.z = 0f;

        previewPlatform = Instantiate(
            platformPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // Disable 3D collider during placement
        Collider platformCollider =
            previewPlatform.GetComponent<Collider>();

        if (platformCollider != null)
            platformCollider.enabled = false;

        // Disable 2D collider during placement
        Collider2D platformCollider2D =
            previewPlatform.GetComponent<Collider2D>();

        if (platformCollider2D != null)
            platformCollider2D.enabled = false;

        ShowPlacementUI();

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlatformSummoned();

        Debug.Log("Platform placement started!");
    }

    void HandleDragging()
    {
        if (gameCamera == null)
            return;

        // Android touch controls
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                if (!IsTouchOverUI(touch.fingerId))
                    BeginDrag(touch.position);
            }

            if (touch.phase == TouchPhase.Moved)
                Drag(touch.position);

            if (touch.phase == TouchPhase.Ended ||
                touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }

        // Mouse controls
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (!IsMouseOverUI())
                    BeginDrag(Input.mousePosition);
            }

            if (Input.GetMouseButton(0) && isDragging)
                Drag(Input.mousePosition);

            if (Input.GetMouseButtonUp(0))
                isDragging = false;
        }
    }

    void BeginDrag(Vector2 screenPosition)
    {
        Vector3 worldPosition = ScreenToWorld(screenPosition);

        Vector2 platformPosition = new Vector2(
            previewPlatform.transform.position.x,
            previewPlatform.transform.position.y
        );

        Vector2 pointerPosition = new Vector2(
            worldPosition.x,
            worldPosition.y
        );

        if (Vector2.Distance(
            platformPosition, pointerPosition) < 2f)
        {
            isDragging = true;

            dragOffset =
                previewPlatform.transform.position -
                worldPosition;
        }
    }

    void Drag(Vector2 screenPosition)
    {
        if (!isDragging)
            return;

        Vector3 worldPosition = ScreenToWorld(screenPosition);

        Vector3 newPosition = worldPosition + dragOffset;

        newPosition.z = previewPlatform.transform.position.z;

        previewPlatform.transform.position = newPosition;
    }

    Vector3 ScreenToWorld(Vector2 screenPosition)
    {
        float distance = Mathf.Abs(
            previewPlatform.transform.position.z -
            gameCamera.transform.position.z
        );

        Vector3 screenPoint = new Vector3(
            screenPosition.x,
            screenPosition.y,
            distance
        );

        Vector3 worldPosition =
            gameCamera.ScreenToWorldPoint(screenPoint);

        worldPosition.z = previewPlatform.transform.position.z;

        return worldPosition;
    }

    bool IsMouseOverUI()
    {
        return EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();
    }

    bool IsTouchOverUI(int fingerId)
    {
        return EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(
                fingerId);
    }

    void UpdateRotationUI()
    {
        if (rotationUI == null || gameCamera == null)
            return;

        Vector3 screenPosition =
            gameCamera.WorldToScreenPoint(
                previewPlatform.transform.position
            );

        rotationUI.position =
            screenPosition + rotationUIOffset;
    }

    public void RotateLeft()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        previewPlatform.transform.Rotate(
            0f, 0f, rotationAmount
        );
    }

    public void RotateRight()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        previewPlatform.transform.Rotate(
            0f, 0f, -rotationAmount
        );
    }

    public void StartRotateLeft()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        rotatingLeft = true;
        rotatingRight = false;
    }

    public void StopRotateLeft()
    {
        rotatingLeft = false;
    }

    public void StartRotateRight()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        rotatingRight = true;
        rotatingLeft = false;
    }

    public void StopRotateRight()
    {
        rotatingRight = false;
    }

    void HandleRotation()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        if (rotatingLeft)
        {
            previewPlatform.transform.Rotate(
                0f, 0f,
                rotationSpeed * Time.unscaledDeltaTime
            );
        }

        if (rotatingRight)
        {
            previewPlatform.transform.Rotate(
                0f, 0f,
                -rotationSpeed * Time.unscaledDeltaTime
            );
        }
    }

    void ShowPlacementUI()
    {
        if (rotationUI != null)
            rotationUI.gameObject.SetActive(true);

        if (confirmButton != null)
            confirmButton.SetActive(true);

        if (cancelButton != null)
            cancelButton.SetActive(true);
    }

    void HidePlacementUI()
    {
        if (rotationUI != null)
            rotationUI.gameObject.SetActive(false);

        if (confirmButton != null)
            confirmButton.SetActive(false);

        if (cancelButton != null)
            cancelButton.SetActive(false);
    }

    public void ConfirmPlacement()
    {
        if (!isPlacingPlatform || previewPlatform == null)
            return;

        Collider platformCollider =
            previewPlatform.GetComponent<Collider>();

        if (platformCollider != null)
            platformCollider.enabled = true;

        Collider2D platformCollider2D =
            previewPlatform.GetComponent<Collider2D>();

        if (platformCollider2D != null)
            platformCollider2D.enabled = true;

        PlatformDrop platformDrop =
            previewPlatform.GetComponent<PlatformDrop>();

        if (platformDrop != null)
        {
            platformDrop.EnableDropping(gameCamera);
        }

        previewPlatform = null;
        platformCount--;

        isPlacingPlatform = false;
        isDragging = false;
        rotatingLeft = false;
        rotatingRight = false;

        HidePlacementUI();

        Time.timeScale = previousTimeScale;

        Debug.Log("Platform placed!");
    }

    public void CancelPlacement()
    {
        if (!isPlacingPlatform)
            return;

        Destroy(previewPlatform);
        previewPlatform = null;

        isPlacingPlatform = false;
        isDragging = false;
        rotatingLeft = false;
        rotatingRight = false;

        HidePlacementUI();

        Time.timeScale = previousTimeScale;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayGestureCanceled();

        Debug.Log("Placement cancelled!");
    }

    void OnDisable()
    {
        rotatingLeft = false;
        rotatingRight = false;

        if (isPlacingPlatform)
        {
            Time.timeScale = previousTimeScale;
        }
    }
}