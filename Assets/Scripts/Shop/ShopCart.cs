using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using System.Collections.Generic;

public class ShopCart : MonoBehaviour
{
    [Header("References")]
    public PlayerMoney playerMoney;

    [Header("Basket")]
    public RectTransform basketCenter;
    public float itemSpacing = 45f;

    [Header("UI")]
    public TMP_Text walletText;
    public TMP_Text totalText;
    public TMP_Text remainingText;
    public TMP_Text messageText;
    public Button checkoutButton;

    [Header("Events")]
    public UnityEvent onCheckoutCompleted;
    public UnityEvent onLeaveShop;

    private List<ShopItem> cart =
        new List<ShopItem>();

    private bool processingCheckout;

    public int CartTotal
    {
        get
        {
            int total = 0;

            foreach (ShopItem item in cart)
            {
                total += item.price;
            }

            return total;
        }
    }

    void Start()
    {
        RefreshUI();
    }

    void OnEnable()
    {
        RefreshUI();
    }

    public void AddItem(ShopItem item)
    {
        if (processingCheckout ||
            playerMoney == null ||
            basketCenter == null ||
            item == null ||
            item.sold ||
            cart.Contains(item))
        {
            return;
        }

        if (item.itemType ==
            ShopItemType.McDeathInsurance)
        {
            if (playerMoney.hasInsurance ||
                InsuranceInCart())
            {
                ShowMessage(
                    "You're already insured!"
                );

                return;
            }
        }

        cart.Add(item);

        // Play item added sound.
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayItemAdded();

        ArrangeBasket();

        ShowMessage("");
        RefreshUI();
    }

    public void RemoveItem(ShopItem item)
    {
        if (processingCheckout ||
            !cart.Contains(item))
        {
            return;
        }

        cart.Remove(item);

        // Play item removed sound.
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayItemRemoved();

        item.ReturnToShelf();

        ArrangeBasket();

        ShowMessage("");
        RefreshUI();
    }

    bool InsuranceInCart()
    {
        foreach (ShopItem item in cart)
        {
            if (item.itemType ==
                ShopItemType.McDeathInsurance)
            {
                return true;
            }
        }

        return false;
    }

    void ArrangeBasket()
    {
        if (basketCenter == null)
            return;

        for (int i = 0; i < cart.Count; i++)
        {
            float offset =
                (i - (cart.Count - 1) / 2f)
                * itemSpacing;

            Vector3 position =
                basketCenter.position +
                basketCenter.right * offset;

            cart[i].MoveToBasket(position);
        }
    }

    public void Checkout()
    {
        if (processingCheckout ||
            playerMoney == null ||
            cart.Count == 0)
        {
            return;
        }

        if (InsuranceInCart() &&
            playerMoney.hasInsurance)
        {
            ShowMessage(
                "You're already insured!"
            );

            return;
        }

        if (CartTotal > playerMoney.walletMons)
        {
            ShowMessage("Not enough Mons!");
            return;
        }

        processingCheckout = true;

        int total = CartTotal;

        if (!playerMoney.SpendMons(total))
        {
            processingCheckout = false;

            ShowMessage("Purchase failed!");
            RefreshUI();

            return;
        }

        foreach (ShopItem item in cart)
        {
            GrantItem(item);
            item.MarkSold();
        }

        cart.Clear();

        playerMoney.SaveEconomy();

        processingCheckout = false;

        // Play successful purchase sound.
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPurchase();

        ShowMessage(
            "Thank you for shopping!"
        );

        RefreshUI();

        onCheckoutCompleted?.Invoke();
    }

    void GrantItem(ShopItem item)
    {
        switch (item.itemType)
        {
            case ShopItemType.Gesture:

                NextLevelSupplies.extraGestures +=
                    item.quantity;

                break;

            case ShopItemType.ColoredPencil:

                NextLevelSupplies.coloredPencils +=
                    item.quantity;

                break;

            case ShopItemType.McDeathInsurance:

                playerMoney.hasInsurance = true;

                break;

            case ShopItemType.ExtraTime:

                NextLevelSupplies.extraSeconds +=
                    item.quantity;

                break;
        }
    }

    public void EmptyBasket()
    {
        if (processingCheckout)
            return;

        // Play removal sound once for the entire basket.
        if (cart.Count > 0 &&
            SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayItemRemoved();
        }

        foreach (ShopItem item in cart)
        {
            item.ReturnToShelf();
        }

        cart.Clear();

        ShowMessage("");
        RefreshUI();
    }

    public void LeaveShop()
    {
        if (processingCheckout)
            return;

        if (cart.Count > 0)
        {
            ShowMessage(
                "Checkout or return your items first!"
            );

            return;
        }

        onLeaveShop?.Invoke();
    }

    public void RefreshUI()
    {
        if (playerMoney == null)
            return;

        int total = CartTotal;

        int remaining =
            playerMoney.walletMons - total;

        if (walletText != null)
        {
            walletText.text =
                "Wallet: " +
                playerMoney.walletMons +
                " Mons";
        }

        if (totalText != null)
        {
            totalText.text =
                "Total: " +
                total +
                " Mons";
        }

        if (remainingText != null)
        {
            remainingText.text =
                "Remaining: " +
                remaining +
                " Mons";

            remainingText.color =
                remaining < 0
                ? Color.red
                : Color.white;
        }

        if (checkoutButton != null)
        {
            checkoutButton.interactable =
                cart.Count > 0 &&
                remaining >= 0 &&
                !processingCheckout;
        }
    }

    void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }
}