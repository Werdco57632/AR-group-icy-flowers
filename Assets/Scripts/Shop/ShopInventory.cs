using UnityEngine;

[CreateAssetMenu(
    fileName = "NewShopInventory",
    menuName = "Canvassia/Shop Inventory")]
public class ShopInventory : ScriptableObject
{
    public string completedLevelID;

    public ShopItemData[] merchandise =
        new ShopItemData[4];
}