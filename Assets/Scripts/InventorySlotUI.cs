using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI amountText;

    public void SetSlot(InventorySlot slot)
    {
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
}
