using UnityEngine;

public enum GestureType
{
    OpenHand,
    PeaceSign,
    PointUp
}

[CreateAssetMenu(
    fileName = "NewShopItem",
    menuName = "Canvassia/Shop Item")]
public class ShopItemData : ScriptableObject
{
    public string itemName;

    [TextArea(2, 5)]
    public string description;

    public Sprite itemSprite;
    public ShopItemType itemType;

    [Header("Gesture Settings")]
    public GestureType gestureType;

    [Header("Purchase Settings")]
    [Min(0)]
    public int price = 10;

    [Min(1)]
    public int quantity = 1;
}