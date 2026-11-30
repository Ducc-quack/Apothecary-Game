using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image iconImage;
    public TextMeshProUGUI amountText;
    private InventorySlot currentSlot;
    public void SetSlot(InventorySlot slot)
    {
        currentSlot = slot;
        iconImage.sprite = slot.item.icon;
        iconImage.enabled = true;

        amountText.text = slot.stackSize > 1 ? slot.stackSize.ToString() : "";
    }

    public void ClearShot()
    {
        iconImage.sprite = null;
        iconImage.enabled = false;
        amountText.text = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentSlot != null && currentSlot.item != null && InventoryToolTip.Instance != null)
        {
            InventoryToolTip.Instance.ShowToolTip(currentSlot.item.name);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (InventoryToolTip.Instance != null)
        {
            InventoryToolTip.Instance.HideToolTip();
        }
    }
}
