using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string id;
    public string itemName;
    public Sprite icon;
    public bool isStackable;
    public int maxStack = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is create
}
