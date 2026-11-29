using UnityEngine;
using TMPro;

public class PlayerMoney : MonoBehaviour
{
    [Header("Economy Settings")]
    public int pointsPerSecond = 10;
    public int pointsPerMon = 100;
    public int pointsPerUnusedGesture = 200;
    public int pointsLostPerDeath = 500;
    public int pointsPerRewardMon = 100;

    [Range(0f, 1f)]
    public float deathPenalty = 0.1f;

    [Header("Money")]
    public int levelMons;
    public int walletMons;

    [Header("McDeath Insurance")]
    public bool hasInsurance;
    public int insuredDeaths;
    public int uninsuredDeaths;

    [Header("Level Results")]
    public int combatScore;
    public int timeBonus;
    public int monsBonus;
    public int unusedGestures;
    public int gestureBonus;
    public int deathScorePenalty;
    public int totalScore;
    public int totalMonsEarned;
    public int totalMonsLost;
    public int finalReward;
    public bool rewardsCollected;

    [Header("References")]
    public PlayerCombo playerCombo;
    public PlayerHealth playerHealth;
    public TMP_Text moneyText;

    private bool wasDead;

    void Awake()
    {
        if (playerCombo == null)
            playerCombo = GetComponent<PlayerCombo>();

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        walletMons = PlayerPrefs.GetInt("WalletMons", 0);

        hasInsurance =
            PlayerPrefs.GetInt("McDeathInsurance", 0) == 1;

        levelMons = 0;
        insuredDeaths = 0;
        uninsuredDeaths = 0;
        totalMonsEarned = 0;
        totalMonsLost = 0;
        unusedGestures = 0;
        gestureBonus = 0;
        rewardsCollected = false;
    }

    void Start()
    {
        UpdateMoneyUI();
    }

    void Update()
    {
        if (rewardsCollected)
            return;

        if (playerHealth != null)
        {
            if (playerHealth.isDead && !wasDead)
                ApplyDeathPenalty();

            wasDead = playerHealth.isDead;
        }

        UpdateMoneyUI();
    }

    public void AddMons(int amount)
    {
        if (amount <= 0 || rewardsCollected)
            return;

        levelMons += amount;
        totalMonsEarned += amount;

        Debug.Log("STONKS! +" + amount + " MONS!");

        UpdateMoneyUI();
    }

    public bool SpendMons(int amount)
    {
        if (amount < 0 || walletMons < amount)
            return false;

        walletMons -= amount;

        SaveEconomy();
        UpdateMoneyUI();

        return true;
    }

    public bool BuyInsurance(int price)
    {
        if (hasInsurance)
            return false;

        if (!SpendMons(price))
            return false;

        hasInsurance = true;

        SaveEconomy();

        Debug.Log("McDeath Insurance activated!");

        return true;
    }

    public void ApplyDeathPenalty()
    {
        if (rewardsCollected)
            return;

        if (hasInsurance)
        {
            hasInsurance = false;
            insuredDeaths++;

            SaveEconomy();

            Debug.Log("McDeath Insurance redeemed!");

            return;
        }

        uninsuredDeaths++;

        int lostMons = Mathf.CeilToInt(
            levelMons * deathPenalty
        );

        lostMons = Mathf.Clamp(
            lostMons, 0, levelMons
        );

        levelMons -= lostMons;
        totalMonsLost += lostMons;

        Debug.Log("McDeath Tax: -" + lostMons + " MONS!");

        UpdateMoneyUI();
    }

    public void CompleteLevel(
        LevelTimer timer,
        int remainingGestures = 0)
    {
        if (rewardsCollected)
            return;

        combatScore = playerCombo != null
            ? playerCombo.totalScore
            : 0;

        int remainingSeconds = timer != null
            ? timer.GetRemainingSeconds()
            : 0;

        unusedGestures = Mathf.Max(
            0, remainingGestures
        );

        timeBonus = remainingSeconds *
            Mathf.Max(0, pointsPerSecond);

        monsBonus = levelMons *
            Mathf.Max(0, pointsPerMon);

        gestureBonus = unusedGestures *
            Mathf.Max(0, pointsPerUnusedGesture);

        deathScorePenalty = uninsuredDeaths *
            Mathf.Max(0, pointsLostPerDeath);

        totalScore = Mathf.Max(
            0,
            combatScore +
            timeBonus +
            monsBonus +
            gestureBonus -
            deathScorePenalty
        );

        finalReward = totalScore /
            Mathf.Max(1, pointsPerRewardMon);

        walletMons += finalReward;

        rewardsCollected = true;
        levelMons = 0;

        SaveEconomy();
        UpdateMoneyUI();

        Debug.Log("COMBAT SCORE: " + combatScore);
        Debug.Log("TIME BONUS: " + timeBonus);
        Debug.Log("MONS BONUS: " + monsBonus);
        Debug.Log("GESTURE BONUS: " + gestureBonus);
        Debug.Log("DEATH PENALTY: -" + deathScorePenalty);
        Debug.Log("TOTAL SCORE: " + totalScore);
        Debug.Log("FINAL REWARD: " + finalReward);
        Debug.Log("WALLET: " + walletMons);
    }

    public void SaveEconomy()
    {
        PlayerPrefs.SetInt(
            "WalletMons", walletMons
        );

        PlayerPrefs.SetInt(
            "McDeathInsurance",
            hasInsurance ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    void UpdateMoneyUI()
    {
        if (moneyText != null)
            moneyText.text = "MONS: " + levelMons;
    }

    [ContextMenu("Test Add 100 Mons")]
    void TestAddMons()
    {
        if (Application.isPlaying)
            AddMons(100);
    }

    [ContextMenu("Test Add 100 Wallet Mons")]
    void TestAddWalletMons()
    {
        if (!Application.isPlaying)
            return;

        walletMons += 100;
        SaveEconomy();
    }

    [ContextMenu("Test Grant Insurance")]
    void TestGrantInsurance()
    {
        if (!Application.isPlaying)
            return;

        hasInsurance = true;
        SaveEconomy();
    }

    [ContextMenu("Test Remove Insurance")]
    void TestRemoveInsurance()
    {
        if (!Application.isPlaying)
            return;

        hasInsurance = false;
        SaveEconomy();
    }

    [ContextMenu("Test Reset Wallet")]
    void TestResetWallet()
    {
        if (!Application.isPlaying)
            return;

        walletMons = 0;
        hasInsurance = false;

        SaveEconomy();
    }
}