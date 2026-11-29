using UnityEngine;

public class LevelSupplyReceiver : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public PlatformPlacementManager platformManager;
    public LevelTimer levelTimer;

    void Start()
    {
        if (playerHealth == null ||
            platformManager == null ||
            levelTimer == null)
        {
            Debug.LogError("Missing supply references!");
            return;
        }

        int gestures = NextLevelSupplies.extraGestures;
        int pencils = NextLevelSupplies.coloredPencils;
        int seconds = NextLevelSupplies.extraSeconds;

        platformManager.platformCount += gestures;

        if (pencils > 0)
            playerHealth.AddColoredPencils(pencils);

        levelTimer.startingTime += seconds;

        levelTimer.ResetTimer();
        levelTimer.ResumeTimer();

        Debug.Log("Extra gestures: " + gestures);
        Debug.Log("Extra colored pencils: " + pencils);
        Debug.Log("Extra seconds: " + seconds);

        NextLevelSupplies.Clear();
    }
}