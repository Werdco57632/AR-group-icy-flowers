using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Stats")]
    public int maxHealth = 3;
    public float strength = 1f;

    [Header("Squish Settings")]
    public float squishDuration = 0.5f;
    public float squishScale = 0.3f;
    public float recoveryDelay = 1f;

    [Header("Recovery Animation")]
    public float unsquishDuration = 0.4f;
    public float bounceStrength = 1.70158f;

    [Header("Current Status")]
    public int currentHealth;
    public bool isSquished = false;
    public bool isTrapped = false;
    public bool isDead = false;

    private Vector3 originalScale;
    private Rigidbody trappingPlatform;
    private Spooker spooker;

    void Start()
    {
        spooker = GetComponent<Spooker>();

        // Assign health based on enemy type.
        if (spooker != null)
            maxHealth = 2;
        else if (GetComponent<Icyrbo>() != null ||
                 GetComponent<Fairyco>() != null)
            maxHealth = 1;

        currentHealth = maxHealth;
        originalScale = transform.localScale;
    }

    public void Squish(Rigidbody platform, float platformWeight)
    {
        if (isDead)
            return;

        // A dropped platform instantly kills Spooker,
        // even if he is already squished.
        if (spooker != null && platform != null)
        {
            StopAllCoroutines();

            currentHealth = 0;
            isSquished = true;
            isTrapped = false;

            ApplySquishScale();

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySquish();

            StartCoroutine(Die());

            return;
        }

        if (isSquished)
            return;

        currentHealth = Mathf.Max(0, currentHealth - 1);

        isSquished = true;

        ApplySquishScale();

        // Spooker deploys spikes after surviving damage.
        if (spooker != null && currentHealth > 0)
            spooker.DeploySpikes();

        // Only play squish sound for platform attacks.
        if (platform != null && SoundManager.Instance != null)
            SoundManager.Instance.PlaySquish();

        Debug.Log(gameObject.name + " got squished! HP: "
            + currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(Die());
            return;
        }

        trappingPlatform = platform;

        isTrapped = strength < platformWeight;

        StartCoroutine(Recover());
    }

    void ApplySquishScale()
    {
        transform.localScale = new Vector3(
            originalScale.x,
            originalScale.y * squishScale,
            originalScale.z
        );
    }

    IEnumerator Recover()
    {
        yield return new WaitForSeconds(squishDuration);

        if (!isTrapped && trappingPlatform != null)
        {
            trappingPlatform.AddForce(
                Vector3.up * strength * 2f,
                ForceMode.Impulse
            );
        }

        float recoveryTimer = 0f;

        while (recoveryTimer < recoveryDelay)
        {
            if (PlatformAbove())
            {
                isTrapped = true;
                recoveryTimer = 0f;
            }
            else
            {
                isTrapped = false;
                recoveryTimer += Time.deltaTime;
            }

            yield return null;
        }

        yield return StartCoroutine(UnsquishAnimation());

        isSquished = false;
        isTrapped = false;
        trappingPlatform = null;

        Debug.Log(gameObject.name + " recovered!");
    }

    IEnumerator UnsquishAnimation()
    {
        Vector3 startingScale = transform.localScale;

        float elapsed = 0f;

        while (elapsed < unsquishDuration)
        {
            if (PlatformAbove())
            {
                transform.localScale = startingScale;

                float timer = 0f;

                while (timer < recoveryDelay)
                {
                    isTrapped = PlatformAbove();

                    if (isTrapped)
                        timer = 0f;
                    else
                        timer += Time.deltaTime;

                    yield return null;
                }

                elapsed = 0f;
            }

            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / unsquishDuration
            );

            float bounce = EaseOutBack(t);

            transform.localScale = Vector3.LerpUnclamped(
                startingScale,
                originalScale,
                bounce
            );

            yield return null;
        }

        transform.localScale = originalScale;
    }

    float EaseOutBack(float t)
    {
        float c1 = bounceStrength;
        float c3 = c1 + 1f;

        return 1f +
            c3 * Mathf.Pow(t - 1f, 3f) +
            c1 * Mathf.Pow(t - 1f, 2f);
    }

    bool PlatformAbove()
    {
        if (trappingPlatform == null)
            return false;

        Collider platformCollider =
            trappingPlatform.GetComponent<Collider>();

        Collider enemyCollider =
            GetComponent<Collider>();

        if (platformCollider == null || enemyCollider == null)
            return false;

        if (!platformCollider.enabled ||
            !trappingPlatform.gameObject.activeInHierarchy)
            return false;

        Bounds p = platformCollider.bounds;
        Bounds e = enemyCollider.bounds;

        float currentScaleRatio =
            Mathf.Abs(transform.localScale.y) /
            Mathf.Max(Mathf.Abs(originalScale.y), 0.01f);

        float recoveryHeight =
            e.size.y / Mathf.Max(currentScaleRatio, 0.01f);

        return p.max.x > e.min.x &&
               p.min.x < e.max.x &&
               p.max.z > e.min.z &&
               p.min.z < e.max.z &&
               p.center.y > e.center.y &&
               p.min.y < e.min.y + recoveryHeight;
    }

    IEnumerator Die()
    {
        isDead = true;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayEnemyDefeated();

        Debug.Log(gameObject.name + " McDied!");

        yield return new WaitForSeconds(squishDuration);

        Destroy(gameObject);
    }
}