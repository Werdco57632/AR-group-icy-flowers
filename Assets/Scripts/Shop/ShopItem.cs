
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum ShopItemType
{
    Gesture,
    ColoredPencil,
    McDeathInsurance,
    ExtraTime
}

public class ShopItem : MonoBehaviour
{
    [Header("Merchandise")]
    public ShopItemType itemType;
    public GestureType gestureType;
    public string itemName;

    [TextArea]
    public string description;

    public int price = 10;
    public int quantity = 1;

    [Header("References")]
    public ShopCart shopCart;
    public RectTransform itemVisual;
    public GameObject itemShadow;
    public Button shelfButton;
    public TMP_Text descriptionText;

    [Header("Animation Settings")]
    public float flightDuration = 0.35f;
    public float arcHeight = 100f;

    [Header("Item State")]
    public bool inBasket;
    public bool sold;

    private Vector3 shelfPosition;
    private Quaternion shelfRotation;
    private Coroutine flightRoutine;

    private void Awake()
    {
        AlignWithShadow();

        shelfButton.onClick.AddListener(ToggleItem);

        ClearSlot();
    }

    private void AlignWithShadow()
    {
        Canvas.ForceUpdateCanvases();

        RectTransform shadowRect =
            itemShadow.GetComponent<RectTransform>();

        itemVisual.pivot = shadowRect.pivot;

        float scaleX =
            shadowRect.lossyScale.x /
            itemVisual.lossyScale.x;

        float scaleY =
            shadowRect.lossyScale.y /
            itemVisual.lossyScale.y;

        itemVisual.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            shadowRect.rect.width * Mathf.Abs(scaleX)
        );

        itemVisual.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            shadowRect.rect.height * Mathf.Abs(scaleY)
        );

        itemVisual.position = shadowRect.position;
        itemVisual.rotation = shadowRect.rotation;

        shelfPosition = itemVisual.position;
        shelfRotation = itemVisual.rotation;
    }

    public void SetItem(ShopItemData data)
    {
        ClearSlot();

        if (data == null)
            return;

        itemName = data.itemName;
        description = data.description;
        itemType = data.itemType;
        gestureType = data.gestureType;
        price = data.price;
        quantity = data.quantity;

        Image visualImage =
            itemVisual.GetComponent<Image>();

        Image shadowImage =
            itemShadow.GetComponent<Image>();

        visualImage.sprite = data.itemSprite;
        visualImage.color = Color.white;
        visualImage.preserveAspect = true;
        visualImage.raycastTarget = false;

        shadowImage.sprite = data.itemSprite;
        shadowImage.preserveAspect = true;
        shadowImage.raycastTarget = false;

        shadowImage.color =
            new Color(0f, 0f, 0f, 0.3f);

        AlignWithShadow();

        itemVisual.gameObject.SetActive(true);
        shelfButton.interactable = true;
    }

    public void ClearSlot()
    {
        if (flightRoutine != null)
        {
            StopCoroutine(flightRoutine);
            flightRoutine = null;
        }

        inBasket = false;
        sold = false;

        itemVisual.position = shelfPosition;
        itemVisual.rotation = shelfRotation;

        itemVisual.gameObject.SetActive(false);
        itemShadow.SetActive(false);

        shelfButton.interactable = false;

        if (descriptionText != null)
            descriptionText.text = "";
    }

    public void ToggleItem()
    {
        if (sold || shopCart == null)
            return;

        if (inBasket)
            shopCart.RemoveItem(this);
        else
            shopCart.AddItem(this);
    }

    public void MoveToBasket(Vector3 targetPosition)
    {
        inBasket = true;
        itemShadow.SetActive(true);

        if (descriptionText != null)
        {
            descriptionText.text =
                itemName + "\n" +
                description + "\n" +
                price + " Mons";
        }

        AnimateTo(
            targetPosition,
            Quaternion.Euler(0f, 0f, 15f)
        );
    }

    public void ReturnToShelf()
    {
        inBasket = false;

        if (descriptionText != null)
            descriptionText.text = "";

        AnimateTo(shelfPosition, shelfRotation);
    }

    public void MarkSold()
    {
        if (flightRoutine != null)
        {
            StopCoroutine(flightRoutine);
            flightRoutine = null;
        }

        sold = true;
        inBasket = false;

        itemVisual.gameObject.SetActive(false);
        itemShadow.SetActive(true);

        shelfButton.interactable = false;

        if (descriptionText != null)
            descriptionText.text = "SOLD";
    }

    private void AnimateTo(
        Vector3 targetPosition,
        Quaternion targetRotation)
    {
        if (flightRoutine != null)
            StopCoroutine(flightRoutine);

        flightRoutine = StartCoroutine(
            FlyItem(targetPosition, targetRotation)
        );
    }

    private IEnumerator FlyItem(
        Vector3 targetPosition,
        Quaternion targetRotation)
    {
        Vector3 startPosition = itemVisual.position;
        Quaternion startRotation = itemVisual.rotation;

        float elapsed = 0f;

        while (elapsed < flightDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / flightDuration
            );

            Vector3 position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            position.y +=
                Mathf.Sin(t * Mathf.PI) * arcHeight;

            itemVisual.position = position;

            itemVisual.rotation = Quaternion.Lerp(
                startRotation,
                targetRotation,
                t
            );

            yield return null;
        }

        itemVisual.position = targetPosition;
        itemVisual.rotation = targetRotation;

        if (!inBasket && !sold)
            itemShadow.SetActive(false);

        flightRoutine = null;
    }

    private void OnDestroy()
    {
        if (shelfButton != null)
            shelfButton.onClick.RemoveListener(ToggleItem);
    }
}
