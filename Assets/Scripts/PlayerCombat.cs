using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Contact Damage")]
    public int contactDamage = 1;

    [Header("Knockback")]
    public float horizontalKnockback = 4f;
    public float verticalKnockback = 4f;

    [Header("Stomp Settings")]
    public float stompBounceForce = 8f;
    public float minimumFallSpeed = 0.1f;

    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;
    private PlayerCombo playerCombo;
    private Rigidbody rb;
    private Collider playerCollider;

    private float previousVerticalSpeed;
    private float lastHarmlessBumpTime = -10f;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
        playerMovement = GetComponent<PlayerMovement>();
        playerCombo = GetComponent<PlayerCombo>();
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
    }

    void FixedUpdate()
    {
        previousVerticalSpeed = rb.linearVelocity.y;
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleEnemyCollision(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        HandleEnemyCollision(collision);
    }

    void HandleEnemyCollision(Collision collision)
    {
        if (playerHealth.isDead)
            return;

        EnemyHealth enemy =
            collision.collider.GetComponentInParent<EnemyHealth>();

        if (enemy == null || enemy.isDead)
            return;

        Spooker spooker = enemy.GetComponent<Spooker>();
        Fairyco fairyco = enemy.GetComponent<Fairyco>();

        bool canStomp =
            spooker == null ||
            !spooker.SpikesDeployed ||
            enemy.isSquished;

        bool stomp = fairyco != null
            ? IsFairycoStomp(collision)
            : IsStomp(collision);

        // Stomping takes priority over contact damage.
        if (stomp && canStomp)
        {
            if (!enemy.isSquished)
            {
                enemy.Squish(null, 0f);

                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlayBonk();

                if (playerCombo != null)
                    playerCombo.RegisterStomp(enemy);

                Debug.Log("ENEMY GOT BONKED!");
            }

            playerMovement.StompBounce(stompBounceForce);
            return;
        }

        CheckEnemyContact(enemy, spooker, fairyco);
    }

    bool IsStomp(Collision collision)
    {
        if (previousVerticalSpeed >= -minimumFallSpeed)
            return false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
                return true;
        }

        return false;
    }

    bool IsFairycoStomp(Collision collision)
    {
        if (IsStomp(collision))
            return true;

        if (playerCollider == null)
            return false;

        Bounds playerBounds = playerCollider.bounds;
        Bounds enemyBounds = collision.collider.bounds;

        // Fairyco must be underneath Sketchsia.
        if (playerBounds.center.y <= enemyBounds.center.y)
            return false;

        // Use relative movement because Fairyco can fly upward.
        float relativeVerticalSpeed =
            collision.relativeVelocity.y;

        bool movingTogether =
            previousVerticalSpeed < -minimumFallSpeed ||
            relativeVerticalSpeed < -minimumFallSpeed;

        if (!movingTogether)
            return false;

        foreach (ContactPoint contact in collision.contacts)
        {
            bool nearFeet =
                contact.point.y <= playerBounds.min.y +
                playerBounds.size.y * 0.3f;

            bool nearHead =
                contact.point.y >= enemyBounds.center.y;

            bool upwardContact =
                contact.normal.y > 0.1f;

            if (nearFeet && nearHead && upwardContact)
                return true;
        }

        return false;
    }

    void CheckEnemyContact(
        EnemyHealth enemy,
        Spooker spooker,
        Fairyco fairyco)
    {
        if (enemy.isDead || enemy.isSquished)
            return;

        // Calm Spooker: harmless bump.
        if (spooker != null && !spooker.SpikesDeployed)
        {
            lastHarmlessBumpTime = Time.fixedTime;

            spooker.DeploySpikes();
            KnockAway(enemy);

            Debug.Log("SPOOKER GOT SPOOKED!");

            return;
        }

        // Grace period after activating spikes.
        if (spooker != null &&
            Time.fixedTime - lastHarmlessBumpTime < 0.2f)
            return;

        // Fairyco only damages during a swoop.
        if (fairyco != null && !fairyco.IsSwooping)
            return;

        if (playerHealth.isInvincible)
            return;

        bool damageTaken =
            playerHealth.TakeDamage(contactDamage);

        if (damageTaken)
        {
            if (spooker != null)
                spooker.PlaySpikeHit();

            KnockAway(enemy);

            Debug.Log("SKETCHSIA GOT BONKED!");
        }
    }

    void KnockAway(EnemyHealth enemy)
    {
        float direction =
            transform.position.x >=
            enemy.transform.position.x ? 1f : -1f;

        playerMovement.ApplyKnockback(
            direction,
            horizontalKnockback,
            verticalKnockback
        );
    }
}