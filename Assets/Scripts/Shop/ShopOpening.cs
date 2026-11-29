
using UnityEngine;

public class ShopOpening : MonoBehaviour
{
    public GameObject shopPanel;
    public ShopInventoryLoader inventoryLoader;
    public LevelExit levelExit;
    public ShopCart shopCart;

    private void Start()
    {
        shopPanel.SetActive(false);
    }

    public void OpenShop()
    {
        Time.timeScale = 0f;

        shopPanel.SetActive(true);

        inventoryLoader.LoadInventory(
            levelExit.levelID
        );

        shopCart.RefreshUI();
    }
}
