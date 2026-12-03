using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int stackSize;

    public InventorySlot(ItemData newItem, int newAmount)
    {
        item = newItem;
        stackSize = newAmount;
    }
}
public class InventoryManager: MonoBehaviour
{
    public static InventoryManager Instance {get; private set;}
    public List<InventorySlot> inventory = new List<InventorySlot>();
    public event Action OnInventoryChanged;
    public List<MailData> collectedMail = new List<MailData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void AddItem(ItemData itemToAdd, int amount = 1)
    {
        if (itemToAdd.isStackable)
        {
            foreach (InventorySlot slot in inventory)
            {
                if (slot.item == itemToAdd && slot.stackSize < itemToAdd.maxStack) 
                {
                    int spaceLeft = itemToAdd.maxStack - slot.stackSize;

                    if (amount <= spaceLeft)
                    {
                        slot.stackSize += amount;
                    OnInventoryChanged?.Invoke();
                    return;
                    }
                    else
                    {
                        slot.stackSize = itemToAdd.maxStack;
                        amount-= spaceLeft;
                    }
                }
            }
        }
        inventory.Add(new InventorySlot(itemToAdd, amount));
        OnInventoryChanged?.Invoke();
    }
    public void AddMail(MailData mailToAdd)
    {
        if (mailToAdd == null) return;
        collectedMail.Add(mailToAdd);
        AddItem(mailToAdd.itemData, 1);
    }
    public void ClearAllMail(ItemData mailItemData)
    {
        collectedMail.Clear();
        inventory.RemoveAll(slot => slot.item == mailItemData);
        OnInventoryChanged?.Invoke();
    }
}