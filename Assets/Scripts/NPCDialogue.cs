using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class NPCDialogue : MonoBehaviour
{
    [Header("Interaction")]
    public Transform player;
    public float interactionDistance = 2f;
    public KeyCode interactionKey = KeyCode.UpArrow;
    public Camera gameCamera;

    [Header("UI References")]
    public GameObject triangle;
    public GameObject speechBubble;
    public TMP_Text dialogueText;

    [Header("Dialogue")]
    [TextArea(2, 5)]
    public string[] dialogueLines;

    private bool isTalking = false;
    private int currentLine = 0;
    private float previousTimeScale = 1f;

    private PlayerHealth playerHealth;

    private static NPCDialogue activeNPC;

    void Start()
    {
        triangle.SetActive(false);
        speechBubble.SetActive(false);

        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();

        if (gameCamera == null)
            gameCamera = Camera.main;
    }

    void Update()
    {
        if (player == null)
            return;

        // Cannot talk while dead
        if (playerHealth != null && playerHealth.isDead)
        {
            CloseDialogue();
            triangle.SetActive(false);
            return;
        }

        // Another NPC is already speaking
        if (activeNPC != null && activeNPC != this)
        {
            triangle.SetActive(false);
            return;
        }

        // Continue current conversation
        if (isTalking)
        {
            if (Input.GetKeyDown(interactionKey))
                NextLine();

            return;
        }

        // Cannot initiate dialogue while game is paused
        if (Time.timeScale == 0f)
        {
            triangle.SetActive(false);
            return;
        }

        float distance = Vector3.Distance(
            player.position, transform.position
        );

        bool inRange = distance <= interactionDistance;

        triangle.SetActive(inRange);

        if (!inRange)
            return;

        if (Input.GetKeyDown(interactionKey))
        {
            Interact();
            return;
        }

        CheckTap();
    }

    void CheckTap()
    {
        // Mobile touchscreen
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (touch.phase != TouchPhase.Began)
                    continue;

                if (EventSystem.current != null &&
                    EventSystem.current.IsPointerOverGameObject(
                        touch.fingerId))
                    continue;

                if (TryTapNPC(touch.position))
                    return;
            }

            return;
        }

        // Mouse support for testing
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null &&
                EventSystem.current.IsPointerOverGameObject())
                return;

            TryTapNPC(Input.mousePosition);
        }
    }

    bool TryTapNPC(Vector2 screenPosition)
    {
        if (gameCamera == null)
            return false;

        Ray ray = gameCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Infinity,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            NPCDialogue tappedNPC =
                hit.collider.GetComponentInParent<NPCDialogue>();

            if (tappedNPC == this)
            {
                Interact();
                return true;
            }
        }

        return false;
    }

    public void Interact()
    {
        if (player == null)
            return;

        if (playerHealth != null && playerHealth.isDead)
            return;

        if (activeNPC != null && activeNPC != this)
            return;

        if (isTalking)
        {
            NextLine();
            return;
        }

        if (Time.timeScale == 0f)
            return;

        if (Vector3.Distance(
            player.position, transform.position
        ) > interactionDistance)
            return;

        if (dialogueLines == null ||
            dialogueLines.Length == 0)
            return;

        StartDialogue();
    }

    void StartDialogue()
    {
        isTalking = true;
        activeNPC = this;
        currentLine = 0;

        triangle.SetActive(false);
        speechBubble.SetActive(true);

        dialogueText.text = dialogueLines[currentLine];

        // Freeze gameplay
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
    }

    public void NextLine()
    {
        if (!isTalking)
            return;

        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            CloseDialogue();
            return;
        }

        dialogueText.text = dialogueLines[currentLine];
    }

    public void CloseDialogue()
    {
        if (!isTalking)
            return;

        isTalking = false;
        currentLine = 0;

        speechBubble.SetActive(false);

        // Resume gameplay
        if (activeNPC == this)
        {
            activeNPC = null;
            Time.timeScale = previousTimeScale;
        }
    }

    void OnDisable()
    {
        CloseDialogue();
    }
}