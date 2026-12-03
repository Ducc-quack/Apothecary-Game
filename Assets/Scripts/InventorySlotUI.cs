    using UnityEngine;
    using UnityEngine.UI;
    using UnityEngine.EventSystems;
    using TMPro;
    using System.Collections.Generic;
    using System.Linq;

    public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Image iconImage;
        public TextMeshProUGUI amountText;
        public GameObject panel;
        public ItemData mailItemData;
        public GameObject mailSubMenu;
        public MailSubButtonUI[] subButtons;
        private InventorySlot currentSlot;

        public void Start()
        {
            if (mailSubMenu == null)
            {
                Transform menuTransform = transform.root.Find("InventoryPanel/MailSubMenu");
                if (menuTransform != null)
                {
                    mailSubMenu = menuTransform.gameObject;
                    subButtons = mailSubMenu.GetComponentsInChildren<MailSubButtonUI>(true);
                }
            }
        }

        public void SetSlot(InventorySlot slot)
        {
            currentSlot = slot;
            iconImage.sprite = slot.item.icon;
            iconImage.enabled = true;
            panel.SetActive(slot.stackSize > 1);
            
            amountText.text = slot.stackSize > 1 ? slot.stackSize.ToString() : "";

            if (mailSubMenu != null) mailSubMenu.SetActive(false);
        }

        public void ClearSlot()
        {
            currentSlot = null;
            iconImage.sprite = null;
            iconImage.enabled = false;
            amountText.text = "";
            panel.SetActive(false);

            if (mailSubMenu != null) mailSubMenu.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (currentSlot == null || currentSlot.item == null) return;

            if (currentSlot.item == mailItemData && mailSubMenu != null)
            {
                List<MailData> uniqueMail = InventoryManager.Instance.collectedMail.Distinct().ToList();
                for (int i = 0; i < subButtons.Length; i++)
                {
                    if (i < uniqueMail.Count)
                    {
                        int count = InventoryManager.Instance.collectedMail.Count(m => m == uniqueMail[i]);
                        subButtons[i].gameObject.SetActive(true);
                        subButtons[i].Setup(uniqueMail[i], count);
                    }
                    else
                    {
                        subButtons[i].gameObject.SetActive(false);
                    }
                }
                RectTransform slotRect = GetComponent<RectTransform>();
                RectTransform menuRect= mailSubMenu.GetComponent<RectTransform>();
                menuRect.pivot = new Vector2(0f, 0.5f);
                menuRect.position = slotRect.position + new Vector3(((slotRect.rect.width * 0.5f) + 8f) * slotRect.lossyScale.x, 0f, 0f);

                mailSubMenu.SetActive(true);
                return;
            }
            if (InventoryToolTip.Instance != null)
            {
                InventoryToolTip.Instance.ShowToolTip(currentSlot.item.name);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (mailSubMenu != null){
                GameObject hoveredObj = eventData.pointerCurrentRaycast.gameObject;
                if (hoveredObj == null || !hoveredObj.transform.IsChildOf(mailSubMenu.transform))
                {
                    mailSubMenu.SetActive(false);
                }
                }
            if (InventoryToolTip.Instance != null) InventoryToolTip.Instance.HideToolTip();
        }
    }
