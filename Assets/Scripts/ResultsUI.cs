using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ResultsUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject resultsPanel;
    public GameObject gameplayHUD;

    [Header("Result Text")]
    public TMP_Text timeText;
    public TMP_Text scoreText;
    public TMP_Text levelMonsText;
    public TMP_Text gesturesText;
    public TMP_Text deathsText;
    public TMP_Text highScoreText;
    public TMP_Text totalScoreText;
    public TMP_Text rewardText;

    [Header("Optional Text")]
    public TMP_Text insuredDeathsText;
    public TMP_Text taxText;
    public TMP_Text walletText;

    [Header("New High Score")]
    public GameObject newHighScoreLabel;

    [Header("Animation")]
    public Animator danceAnimator;

    public float animationIntroDuration = 1.2f;
    public float revealDelay = 0.5f;
    public float countDuration = 1f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip revealSound;
    public AudioClip highScoreSound;

    [Header("Navigation")]
    public Button continueButton;
    public string nextSceneName;

    [Header("Shop Intermission")]
    public bool openShopAfterResults;
    public UnityEvent onOpenShop;

    [Header("End of Demo")]
    public bool finalLevel;
    public UnityEvent onDemoCompleted;

    private Coroutine resultsCoroutine;
    private LevelExit currentResults;
    private bool resultsFinished;
    private bool navigationStarted;

    void Start()
    {
        resultsPanel.SetActive(false);
    }

    public void ShowResults(LevelExit results)
    {
        currentResults = results;

        resultsFinished = false;
        navigationStarted = false;

        if (resultsCoroutine != null)
            StopCoroutine(resultsCoroutine);

        if (gameplayHUD != null)
            gameplayHUD.SetActive(false);

        resultsPanel.SetActive(true);

        if (danceAnimator != null)
        {
            danceAnimator.updateMode =
                AnimatorUpdateMode.UnscaledTime;

            danceAnimator.Rebind();
            danceAnimator.Update(0f);
        }

        ResetDisplay();

        resultsCoroutine = StartCoroutine(
            RevealResults()
        );
    }

    void ResetDisplay()
    {
        SetText(timeText, "");
        SetText(scoreText, "");
        SetText(levelMonsText, "");
        SetText(gesturesText, "");
        SetText(deathsText, "");
        SetText(highScoreText, "");
        SetText(totalScoreText, "");
        SetText(rewardText, "");

        SetText(insuredDeathsText, "");
        SetText(taxText, "");
        SetText(walletText, "");

        if (newHighScoreLabel != null)
            newHighScoreLabel.SetActive(false);

        if (continueButton != null)
            continueButton.gameObject.SetActive(false);
    }

    IEnumerator RevealResults()
    {
        // Wait for Sketchsia's victory animation.
        yield return new WaitForSecondsRealtime(
            animationIntroDuration
        );

        // Remaining time.
        SetText(
            timeText,
            "Time left: " +
            currentResults.remainingSeconds +
            " (+" +
            currentResults.timeBonus + ")"
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Combat score.
        SetText(
            scoreText,
            "Score: " +
            currentResults.finalScore
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Remaining level Mons.
        SetText(
            levelMonsText,
            "Level Mons: " +
            currentResults.collectedMons +
            " (+" +
            currentResults.monsBonus + ")"
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Unused gestures.
        SetText(
            gesturesText,
            "Unused gestures: " +
            currentResults.unusedGestures +
            " (+" +
            currentResults.gestureBonus + ")"
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Death penalties.
        SetText(
            deathsText,
            "Uninsured deaths: " +
            currentResults.uninsuredDeaths +
            " (-" +
            currentResults.deathScorePenalty + ")"
        );

        SetText(
            insuredDeathsText,
            "Insured deaths: " +
            currentResults.insuredDeaths
        );

        SetText(
            taxText,
            "McDeath Tax: -" +
            currentResults.monsLost + " Mons"
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Previous high score.
        SetText(
            highScoreText,
            "Current Hi-Score: " +
            currentResults.previousHighScore
        );

        PlaySound(revealSound);

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Count up to total score.
        yield return StartCoroutine(
            CountNumber(
                totalScoreText,
                "Total score: ",
                currentResults.totalScore,
                ""
            )
        );

        // Announce new high score.
        if (currentResults.newHighScore)
        {
            if (newHighScoreLabel != null)
                newHighScoreLabel.SetActive(true);

            PlaySound(highScoreSound);

            SetText(
                highScoreText,
                "Current Hi-Score: " +
                currentResults.currentHighScore
            );
        }

        yield return new WaitForSecondsRealtime(
            revealDelay
        );

        // Count up to the final reward.
        yield return StartCoroutine(
            CountNumber(
                rewardText,
                "Reward: ",
                currentResults.finalMons,
                " Mons"
            )
        );

        SetText(
            walletText,
            "Wallet: " +
            currentResults.walletBalance +
            " Mons"
        );

        resultsFinished = true;

        if (continueButton != null)
            continueButton.gameObject.SetActive(true);

        resultsCoroutine = null;
    }

    IEnumerator CountNumber(
        TMP_Text target,
        string prefix,
        int finalNumber,
        string suffix)
    {
        if (target == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < countDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed /
                Mathf.Max(0.01f, countDuration)
            );

            int number = Mathf.RoundToInt(
                Mathf.Lerp(
                    0,
                    finalNumber,
                    progress
                )
            );

            target.text =
                prefix + number + suffix;

            yield return null;
        }

        target.text =
            prefix + finalNumber + suffix;

        PlaySound(revealSound);
    }

    void SetText(TMP_Text target, string value)
    {
        if (target != null)
            target.text = value;
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void Continue()
    {
        if (!resultsFinished || navigationStarted)
            return;

        if (finalLevel)
        {
            navigationStarted = true;

            resultsPanel.SetActive(false);

            onDemoCompleted?.Invoke();

            return;
        }

        if (openShopAfterResults)
        {
            navigationStarted = true;

            resultsPanel.SetActive(false);

            onOpenShop?.Invoke();

            return;
        }

        LoadNextLevel();
    }

    public void LoadNextLevel()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning(
                "Next scene not assigned!"
            );

            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(
            nextSceneName))
        {
            Debug.LogError(
                "Next scene cannot be loaded!"
            );

            return;
        }

        navigationStarted = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(nextSceneName);
    }

    public void ReplayLevel()
    {
        NextLevelSupplies.Clear();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}