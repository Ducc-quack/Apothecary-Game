using UnityEngine;
using TMPro;
public class InventoryToolTip : MonoBehaviour
{
    public static InventoryToolTip Instance;
    public GameObject tooltipPanel;
    public TextMeshProUGUI ItemNameText;
    public Vector2 offset = new Vector2(15f, -15f);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Instance= this;
        HideToolTip();
    }

    // Update is called once per frame
    private void Update()
    {
        if (tooltipPanel != null && tooltipPanel.activeSelf)
        {
            tooltipPanel.transform.position = (Vector2)Input.mousePosition + offset;
        }
    }

    public void ShowToolTip(string itemName)
    {
        if (tooltipPanel == null || string.IsNullOrEmpty(itemName)) return;

        ItemNameText.text = itemName;
        tooltipPanel.SetActive(true);
        tooltipPanel.transform.position = (Vector2)Input.mousePosition + offset;
    }

    public void HideToolTip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
}
