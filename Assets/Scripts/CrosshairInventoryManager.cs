using UnityEngine;

public class CrosshairInventoryManager : MonoBehaviour
{
    public GameObject Crosshair;
    public KeyCode inventoryKey = KeyCode.I;
    public bool InventoryOpen;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            InventoryOpen = !InventoryOpen;
            Crosshair.SetActive(!InventoryOpen);
        }
    }
}
