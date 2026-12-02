using UnityEngine;

[RequireComponent(typeof(EnemyHealth), typeof(Rigidbody))]
public class Spooker : MonoBehaviour
{
    public GameObject spikeVisual;

    [Header("Voice Settings")]
    public AudioClip calmVoice;
    public AudioClip spookedVoice;
    public AudioClip spikeHitVoice;
    public float calmInterval = 5f;

    [Header("Hearing Range")]
    public float hearingRange = 6f;

    public bool SpikesDeployed { get; private set; }

    private EnemyHealth health;
    private Transform player;
    private float timer;

    void Awake()
    {
        health = GetComponent<EnemyHealth>();

        Rigidbody rb = GetComponent<Rigidbody>();

        rb.constraints |=
            RigidbodyConstraints.FreezePositionX |
            RigidbodyConstraints.FreezePositionZ |
            RigidbodyConstraints.FreezeRotation;

        if (spikeVisual != null)
            spikeVisual.SetActive(false);

        timer = calmInterval;
    }

    void Start()
    {
        PlayerHealth playerHealth =
            FindFirstObjectByType<PlayerHealth>();

        if (playerHealth != null)
            player = playerHealth.transform;
    }

    void Update()
    {
        if (SpikesDeployed ||
            health.isDead ||
            calmInterval <= 0f)
            return;

        // Stay quiet when the player is far away
        if (!IsPlayerNearby())
        {
            timer = calmInterval;
            return;
        }

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            Play(calmVoice);
            timer = calmInterval;
        }
    }

    bool IsPlayerNearby()
    {
        if (player == null)
            return false;

        return Vector3.Distance(
            transform.position,
            player.position
        ) <= hearingRange;
    }

    public void DeploySpikes()
    {
        if (SpikesDeployed)
            return;

        SpikesDeployed = true;

        if (spikeVisual != null)
            spikeVisual.SetActive(true);

        Play(spookedVoice);
    }

    public void PlaySpikeHit()
    {
        Play(spikeHitVoice);
    }

    void Play(AudioClip clip)
    {
        if (!IsPlayerNearby())
            return;

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound(clip, true);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            hearingRange
        );
    }
}