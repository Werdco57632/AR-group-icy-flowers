using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("References")]
    public LevelTimer levelTimer;
    public ResultsUI resultsUI;
    public PlatformPlacementManager platformManager;

    [Header("Music")]
    public AudioSource villageMusic;
    public AudioSource victoryShopMusic;

    [Header("Level Settings")]
    public string levelID;

    [Header("Status")]
    public bool levelCompleted;

    [Header("Results")]
    public int finalScore;
    public int remainingSeconds;
    public int collectedMons;
    public int scoreBonus;
    public int timeBonus;
    public int monsBonus;
    public int unusedGestures;
    public int gestureBonus;
    public int monsLost;
    public int insuredDeaths;
    public int uninsuredDeaths;
    public int deathScorePenalty;
    public int totalScore;
    public int previousHighScore;
    public int currentHighScore;
    public int finalMons;
    public int walletBalance;
    public bool newHighScore;

    [Header("Events")]
    public UnityEvent onLevelCompleted;

    void OnTriggerEnter(Collider other)
    {
        if (levelCompleted)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null || playerHealth.isDead)
            return;

        PlayerCombo playerCombo =
            playerHealth.GetComponent<PlayerCombo>();

        PlayerMoney playerMoney =
            playerHealth.GetComponent<PlayerMoney>();

        if (levelTimer == null ||
            playerMoney == null ||
            playerCombo == null ||
            platformManager == null)
        {
            Debug.LogError(
                "Missing level exit references!"
            );

            return;
        }

        if (levelTimer.timeExpired ||
            playerMoney.rewardsCollected)
            return;

        levelCompleted = true;

        // Stop the countdown and warning sound.
        levelTimer.StopTimer();

        // Switch from Village to Victory/Shop music.
        SwitchMusic();

        // Play level completion sound.
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayGoal();

        remainingSeconds =
            levelTimer.GetRemainingSeconds();

        // Bank any unfinished combo.
        playerCombo.BankCombo();

        finalScore = playerCombo.totalScore;

        // Record resources before calculating rewards.
        collectedMons = playerMoney.levelMons;

        unusedGestures = Mathf.Max(
            0, platformManager.platformCount
        );

        // Calculate score and deposit reward.
        playerMoney.CompleteLevel(
            levelTimer,
            unusedGestures
        );

        // Store results for the UI.
        scoreBonus = playerMoney.combatScore;
        timeBonus = playerMoney.timeBonus;
        monsBonus = playerMoney.monsBonus;
        gestureBonus = playerMoney.gestureBonus;

        monsLost = playerMoney.totalMonsLost;

        insuredDeaths = playerMoney.insuredDeaths;
        uninsuredDeaths = playerMoney.uninsuredDeaths;

        deathScorePenalty =
            playerMoney.deathScorePenalty;

        totalScore = playerMoney.totalScore;
        finalMons = playerMoney.finalReward;
        walletBalance = playerMoney.walletMons;

        // Remove unused temporary resources.
        playerHealth.ClearColoredPencils();

        platformManager.platformCount = 0;

        // Save the high score.
        SaveHighScore();

        // Freeze gameplay.
        Time.timeScale = 0f;

        // Open the results screen.
        if (resultsUI != null)
        {
            resultsUI.ShowResults(this);
        }
        else
        {
            Debug.LogWarning(
                "Results UI not assigned!"
            );
        }

        onLevelCompleted?.Invoke();
    }

    void SwitchMusic()
    {
        if (villageMusic != null)
            villageMusic.Stop();

        if (victoryShopMusic != null)
        {
            victoryShopMusic.loop = true;

            if (!victoryShopMusic.isPlaying)
                victoryShopMusic.Play();
        }
    }

    void SaveHighScore()
    {
        string id = string.IsNullOrEmpty(levelID)
            ? SceneManager.GetActiveScene().name
            : levelID;

        string key = "HighScore_" + id;

        previousHighScore =
            PlayerPrefs.GetInt(key, 0);

        newHighScore =
            totalScore > previousHighScore;

        if (newHighScore)
        {
            PlayerPrefs.SetInt(key, totalScore);
            PlayerPrefs.Save();
        }

        currentHighScore = Mathf.Max(
            previousHighScore,
            totalScore
        );
    }

    [ContextMenu("Reset Level High Score")]
    void ResetHighScore()
    {
        string id = string.IsNullOrEmpty(levelID)
            ? SceneManager.GetActiveScene().name
            : levelID;

        PlayerPrefs.DeleteKey("HighScore_" + id);
        PlayerPrefs.Save();

        Debug.Log("High score reset for " + id);
    }
}