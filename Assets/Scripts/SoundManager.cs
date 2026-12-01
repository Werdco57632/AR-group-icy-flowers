using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Combat")]
    public AudioClip enemyBonk;
    public AudioClip enemySquish;
    public AudioClip enemyDefeated;
    public AudioClip damageTaken;
    public AudioClip playerDeath;
    public AudioClip playerRespawn;
    public AudioClip comboBanked;

    [Header("Movement")]
    public AudioClip jump;
    public AudioClip landing;
    public AudioClip clothesline;
    public AudioClip monCollected;

    [Header("Gestures")]
    public AudioClip handDetected;
    public AudioClip gestureRecognized;
    public AudioClip platformSummoned;
    public AudioClip platformImpact;
    public AudioClip peaceSign;
    public AudioClip pointUp;
    public AudioClip gestureCanceled;
    public AudioClip gestureUnavailable;

    [Header("Level Events")]
    public AudioClip goalReached;
    public AudioClip checkpointActivated;
    public AudioClip timerWarning;
    public AudioClip newHighScore;

    [Header("Interface and Shop")]
    public AudioClip buttonPressed;
    public AudioClip itemAdded;
    public AudioClip itemRemoved;
    public AudioClip purchaseSuccessful;
    public AudioClip dialogueBlip;
    public AudioClip resultsTick;

    [Header("Pitch Randomization")]
    public float minimumPitch = 0.9f;
    public float maximumPitch = 1.1f;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlaySound(AudioClip clip, bool randomPitch = false)
    {
        if (clip == null)
            return;

        audioSource.pitch = randomPitch
            ? Random.Range(minimumPitch, maximumPitch)
            : 1f;

        audioSource.PlayOneShot(clip);
    }

    // Combat

    public void PlayBonk()
        => PlaySound(enemyBonk, true);

    public void PlaySquish()
        => PlaySound(enemySquish, true);

    public void PlayEnemyDefeated()
        => PlaySound(enemyDefeated, true);

    public void PlayDamage()
        => PlaySound(damageTaken, true);

    public void PlayDeath()
        => PlaySound(playerDeath);

    public void PlayRespawn()
        => PlaySound(playerRespawn);

    public void PlayCombo()
        => PlaySound(comboBanked);

    // Movement

    public void PlayJump()
        => PlaySound(jump, true);

    public void PlayLanding()
        => PlaySound(landing, true);

    public void PlayClothesline()
        => PlaySound(clothesline);

    public void PlayMonCollected()
        => PlaySound(monCollected, true);

    // Gestures

    public void PlayHandDetected()
        => PlaySound(handDetected);

    public void PlayGestureRecognized()
        => PlaySound(gestureRecognized);

    public void PlayPlatformSummoned()
        => PlaySound(platformSummoned);

    public void PlayPlatformImpact()
        => PlaySound(platformImpact, true);

    public void PlayPeaceSign()
        => PlaySound(peaceSign, true);

    public void PlayPointUp()
        => PlaySound(pointUp);

    public void PlayGestureCanceled()
        => PlaySound(gestureCanceled);

    public void PlayGestureUnavailable()
        => PlaySound(gestureUnavailable);

    // Level Events

    public void PlayGoal()
        => PlaySound(goalReached);

    public void PlayCheckpoint()
        => PlaySound(checkpointActivated);

    public void PlayTimerWarning()
        => PlaySound(timerWarning);

    public void PlayHighScore()
        => PlaySound(newHighScore);

    // Interface and Shop

    public void PlayButton()
        => PlaySound(buttonPressed);

    public void PlayItemAdded()
        => PlaySound(itemAdded, true);

    public void PlayItemRemoved()
        => PlaySound(itemRemoved, true);

    public void PlayPurchase()
        => PlaySound(purchaseSuccessful);

    public void PlayDialogueBlip()
        => PlaySound(dialogueBlip, true);

    public void PlayResultsTick()
        => PlaySound(resultsTick);

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    [ContextMenu("Test Bonk")]
    void TestBonk()
    {
        PlayBonk();
    }

    [ContextMenu("Test Combo")]
    void TestCombo()
    {
        PlayCombo();
    }

    [ContextMenu("Test Death")]
    void TestDeath()
    {
        PlayDeath();
    }
}