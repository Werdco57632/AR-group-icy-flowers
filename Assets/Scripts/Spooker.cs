using UnityEngine;

[RequireComponent(typeof(EnemyHealth), typeof(Rigidbody))]
public class Spooker : MonoBehaviour
{
    public GameObject spikeVisual;
    public AudioClip calmVoice, spookedVoice, spikeHitVoice;
    public float calmInterval = 5f;
    public bool SpikesDeployed { get; private set; }
    private EnemyHealth health;
    private float timer;

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.constraints |= RigidbodyConstraints.FreezePositionX |
            RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        if (spikeVisual != null) spikeVisual.SetActive(false);
        timer = calmInterval;
    }
    void Update()
    {
        if (SpikesDeployed || health.isDead || calmInterval <= 0) return;
        timer -= Time.deltaTime;
        if (timer <= 0) { Play(calmVoice); timer = calmInterval; }
    }
    public void DeploySpikes()
    {
        if (SpikesDeployed) return;
        SpikesDeployed = true;
        if (spikeVisual != null) spikeVisual.SetActive(true);
        Play(spookedVoice);
    }
    public void PlaySpikeHit() => Play(spikeHitVoice);
    void Play(AudioClip clip)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlaySound(clip, true);
    }
}
