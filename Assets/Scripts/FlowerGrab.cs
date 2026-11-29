using UnityEngine;

public class FlowerGrab : MonoBehaviour, IInteracter, IGrabber
{
    public ItemData itemData;
    public int amount = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Interact()
    {
        Grab();
    }

    // Update is called once per frame
    public void Grab()
    {
        if (InventoryManager.Instance != null && itemData != null)
        {
            InventoryManager.Instance.AddItem(itemData, amount);
            Destroy(gameObject);
        }
    }

    public string GetInteractText()
    {
        return "Pick Flower";
    } 
}
