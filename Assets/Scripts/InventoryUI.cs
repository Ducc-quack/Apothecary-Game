using UnityEngine;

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
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= UpdateUI;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            Debug.Log("Inventory Key Pressed");

            if (inventoryPanel != null)
            {
                inventoryPanel.SetActive(!inventoryPanel.activeSelf);
                Debug.Log("Inventory Opened");
            }
        }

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
