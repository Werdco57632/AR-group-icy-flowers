using UnityEngine;
using UnityEngine.UI;

public class ResultsBackground : MonoBehaviour
{
    public RawImage background;

    [Header("Scroll Settings")]
    public float scrollSpeedX = 0.1f;
    public float scrollSpeedY = 0f;

    void Awake()
    {
        if (background == null)
            background = GetComponent<RawImage>();
    }

    void Update()
    {
        if (background == null)
            return;

        Rect uv = background.uvRect;

        uv.x += scrollSpeedX * Time.unscaledDeltaTime;
        uv.y += scrollSpeedY * Time.unscaledDeltaTime;

        uv.x = Mathf.Repeat(uv.x, 1f);
        uv.y = Mathf.Repeat(uv.y, 1f);

        background.uvRect = uv;
    }
}