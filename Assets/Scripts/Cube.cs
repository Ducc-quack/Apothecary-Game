using UnityEngine;

public class Cube : MonoBehaviour, IInteracter, IGrabber
{
    public ItemData itemData;
    public int amount = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Interact()
    {
        Grab();
    }
    public void Grab()
    {
        if (InventoryManager.Instance != null && itemData != null)
        {
            InventoryManager.Instance.AddItem(itemData, amount);
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
   public string GetInteractText()
    {
        return "Grab Cube";
    }
}
