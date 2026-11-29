using UnityEngine;

public static class NextLevelSupplies
{
    public static int extraGestures;
    public static int coloredPencils;
    public static int extraSeconds;

    public static void Clear()
    {
        extraGestures = 0;
        coloredPencils = 0;
        extraSeconds = 0;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSupplies()
    {
        Clear();
    }
}