
using UnityEngine;

public class ShopInventoryLoader : MonoBehaviour
{
    [Header("Available Inventories")]
    public ShopInventory[] inventories;

    [Header("Merchandise Slots")]
    public ShopItem[] slots;

    public void LoadInventory(string levelID)
    {
        ShopInventory selectedInventory = null;

        foreach (ShopInventory inventory in inventories)
        {
            if (inventory != null &&
                inventory.completedLevelID == levelID)
            {
                selectedInventory = inventory;
                break;
            }
        }

        foreach (ShopItem slot in slots)
        {
            if (slot != null)
                slot.ClearSlot();
        }

        if (selectedInventory == null)
        {
            Debug.LogWarning(
                "No shop inventory found for: " + levelID
            );
            return;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null &&
                i < selectedInventory.merchandise.Length)
            {
                slots[i].SetItem(
                    selectedInventory.merchandise[i]
                );
            }
        }
    }

    [ContextMenu("Test Village Inventory")]
    public void TestVillageInventory()
    {
        LoadInventory("Village");
    }
}
