using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public Transform slotsParent;
    public GameObject slotsPrefab;
    public KeyCode inventoryKey = KeyCode.I;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += UpdateUI;
            UpdateUI();
        }
        SetInventory(false);   
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= UpdateUI;
        }
        Time.timeScale = 1f;

    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            Debug.Log("Inventory Key Pressed");

            if (inventoryPanel != null)
            {
                SetInventory(!inventoryPanel.activeSelf);
                Debug.Log("Inventory Opened");
            }
        }

    }

    private void SetInventory(bool isOpen)
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
        }

        if (!isOpen && InventoryToolTip.Instance != null)
        {
            InventoryToolTip.Instance.HideToolTip();
        }

        Time.timeScale = isOpen ? 0f : 1f;

        Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isOpen;
    }

    private void UpdateUI()
    {
        foreach (Transform child in slotsParent)
        {
            Destroy(child.gameObject);
        } 
        foreach (InventorySlot slot in InventoryManager.Instance.inventory)
        {
            GameObject newSlot = Instantiate(slotsPrefab, slotsParent);
            newSlot.GetComponent<InventorySlotUI>().SetSlot(slot);
        }
    }
}
