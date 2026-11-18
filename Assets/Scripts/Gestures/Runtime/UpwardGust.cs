using UnityEngine;

namespace IcyFlowers.Gestures
{
    [DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
    public sealed class UpwardGust : MonoBehaviour
    {
        [Header("Lift")]
        [SerializeField, Min(.05f)] float duration = .7f;
        [SerializeField, Min(0)] float upwardAcceleration = 30f;
        [SerializeField, Min(0)] float minimumLaunchSpeed = 3.5f;
        [SerializeField, Min(.1f)] float maximumRiseSpeed = 10f;
        [SerializeField, Min(0)] float cooldown = 1.5f;
        [Header("Presentation")]
        [SerializeField] Sprite windSprite;
        [SerializeField] bool keyboardPreview = false;
        [SerializeField] KeyCode previewKey = KeyCode.G;

        Rigidbody body;
        Collider playerCollider;
        GustVisual visual;
        float remaining, nextAllowedTime;
        public bool IsActive => remaining > 0;
        public float CooldownRemaining => Mathf.Max(0, nextAllowedTime - Time.time);

        void Awake()
        {
            body = GetComponent<Rigidbody>();
            playerCollider = GetComponent<Collider>();
        }

        public void SetWindSprite(Sprite sprite) { windSprite = sprite; }
        public void SetKeyboardPreview(bool enabled) { keyboardPreview = enabled; }
        public void ActivateGust() { TryActivate(); }

        public bool TryActivate()
        {
            if (!CanLift() || IsActive || Time.time < nextAllowedTime) return false;
            remaining = duration;
            nextAllowedTime = Time.time + cooldown;
            var velocity = body.linearVelocity;
            velocity.y = Mathf.Max(velocity.y, Mathf.Min(minimumLaunchSpeed, maximumRiseSpeed));
            body.linearVelocity = velocity;
            if (visual == null)
            {
                var effect = new GameObject("Pointing up - wind spirit");
                effect.transform.SetParent(transform, false);
                effect.layer = gameObject.layer;
                visual = effect.AddComponent<GustVisual>();
                visual.Initialize(windSprite);
            }
            visual.gameObject.SetActive(true);
            visual.Present(0);
            return true;
        }

        bool CanLift() => isActiveAndEnabled && Time.timeScale > 0 && body != null &&
            !body.isKinematic && body.detectCollisions && body.gameObject.activeInHierarchy &&
            (playerCollider == null || playerCollider.enabled);

        void Update()
        {
            if (keyboardPreview && Input.GetKeyDown(previewKey)) ActivateGust();
            if (IsActive && visual != null) visual.Present(1f - remaining / duration);
        }

        void FixedUpdate()
        {
            if (!IsActive) return;
            if (!CanLift()) { CancelGust(); return; }
            // Do not overwrite lateral motion or a stronger launch from another mechanic.
            float headroom = maximumRiseSpeed - body.linearVelocity.y;
            if (headroom > 0)
                body.AddForce(Vector3.up * Mathf.Min(upwardAcceleration, headroom / Time.fixedDeltaTime), ForceMode.Acceleration);
            remaining = Mathf.Max(0, remaining - Time.fixedDeltaTime);
            if (!IsActive && visual != null) visual.gameObject.SetActive(false);
        }

        public void CancelGust()
        {
            remaining = 0;
            if (visual != null) visual.gameObject.SetActive(false);
        }
        void OnDisable() { CancelGust(); }
    }
}
