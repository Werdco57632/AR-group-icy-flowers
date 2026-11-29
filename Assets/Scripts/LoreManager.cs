
using UnityEngine;

public class LoreManager : MonoBehaviour
{
    [System.Serializable]
    public class LoreEntry
    {
        public string title;

        [TextArea(3, 10)]
        public string content;

        [Min(0)]
        public int price = 5;
    }

    [Header("References")]
    public PlayerMoney playerMoney;

    [Header("Lore Collection")]
    public LoreEntry[] loreEntries;

    private const string SaveKey =
        "UnlockedLoreCount";

    public int UnlockedCount
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetInt(SaveKey, 0),
                0,
                TotalEntries
            );
        }
    }

    public int TotalEntries
    {
        get
        {
            return loreEntries == null
                ? 0
                : loreEntries.Length;
        }
    }

    public bool HasMoreLore()
    {
        return UnlockedCount < TotalEntries;
    }

    public LoreEntry GetNextEntry()
    {
        if (!HasMoreLore())
            return null;

        return loreEntries[UnlockedCount];
    }

    public bool CanAffordNextEntry()
    {
        LoreEntry entry = GetNextEntry();

        if (entry == null || playerMoney == null)
            return false;

        return playerMoney.walletMons >= entry.price;
    }

    public bool PurchaseNextEntry(out LoreEntry purchased)
    {
        purchased = null;

        if (!CanAffordNextEntry())
            return false;

        int index = UnlockedCount;
        LoreEntry entry = loreEntries[index];

        if (!playerMoney.SpendMons(entry.price))
            return false;

        PlayerPrefs.SetInt(SaveKey, index + 1);
        PlayerPrefs.Save();

        purchased = entry;

        Debug.Log("Lore unlocked: " + entry.title);

        return true;
    }

    public LoreEntry GetUnlockedEntry(int index)
    {
        if (index < 0 || index >= UnlockedCount)
            return null;

        return loreEntries[index];
    }

    [ContextMenu("Reset Lore Collection")]
    public void ResetLoreCollection()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();

        Debug.Log("Lore collection reset.");
    }
}
