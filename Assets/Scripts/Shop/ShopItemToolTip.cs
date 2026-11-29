
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ShopItemTooltip : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public ShopItem shopItem;
    public TMP_Text tooltipText;
    public RectTransform tooltipBackground;

    public float horizontalOffset = 15f;

    private void Start()
    {
        tooltipText.gameObject.SetActive(true);
        tooltipBackground.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (shopItem.sold ||
            !shopItem.shelfButton.interactable)
            return;

        tooltipText.text =
            "<b>" + shopItem.itemName + "</b>\n" +
            shopItem.description + "\n" +
            shopItem.price + " Mons";

        RectTransform slotRect =
            GetComponent<RectTransform>();

        Vector3[] corners = new Vector3[4];
        slotRect.GetWorldCorners(corners);

        Vector3 rightCenter =
            (corners[2] + corners[3]) / 2f;

        tooltipBackground.pivot =
            new Vector2(0f, 0.5f);

        tooltipBackground.position =
            rightCenter +
            tooltipBackground.parent.TransformVector(
                Vector3.right * horizontalOffset
            );

        tooltipBackground.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipBackground.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (tooltipBackground != null)
            tooltipBackground.gameObject.SetActive(false);
    }
}
