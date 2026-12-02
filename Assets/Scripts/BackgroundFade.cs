using UnityEngine;

public class BackgroundFade : MonoBehaviour
{
    [Header("Hand Tracking")]
    [SerializeField] private HandGestures handGestures;

    [Header("Fade Settings")]
    [SerializeField] private float fadeDuration = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float fadedOpacity = 0f;

    [SerializeField] private float handLostDelay = 0.25f;

    [Header("Keyboard Testing")]
    [SerializeField] private bool keyboardPreview = true;
    [SerializeField] private KeyCode previewKey = KeyCode.F;

    private SpriteRenderer[] sprites;
    private float[] originalAlphas;

    private float currentOpacity = 1f;
    private float lastHandTime = float.NegativeInfinity;

    private void Awake()
    {
        sprites = GetComponentsInChildren<SpriteRenderer>(true);

        originalAlphas = new float[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originalAlphas[i] = sprites[i].color.a;
        }
    }

    private void Update()
    {
        bool handDetected =
            handGestures != null && handGestures.HandDetected;

        if (keyboardPreview && Input.GetKey(previewKey))
        {
            handDetected = true;
        }

        if (handDetected)
        {
            lastHandTime = Time.unscaledTime;
        }

        bool shouldFade =
            Time.unscaledTime - lastHandTime <= handLostDelay;

        float targetOpacity = shouldFade ? fadedOpacity : 1f;

        currentOpacity = Mathf.MoveTowards(
            currentOpacity,
            targetOpacity,
            Time.unscaledDeltaTime / Mathf.Max(0.01f, fadeDuration)
        );

        for (int i = 0; i < sprites.Length; i++)
        {
            Color color = sprites[i].color;
            color.a = originalAlphas[i] * currentOpacity;
            sprites[i].color = color;
        }
    }
}