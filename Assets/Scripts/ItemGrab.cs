using UnityEngine;

public class ItemGrab : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    // Update is called once per frame
    private void Grab()
    {
        InventoryManager.Instance.AddItem(itemData, amount);
        Destroy(gameObject);
    }

}
