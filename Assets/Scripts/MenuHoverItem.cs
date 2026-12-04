using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MenuHoverItem : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI buttonText;
    public GameObject checkmark;

    private string originalText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (buttonText != null) originalText = buttonText.text;
        if (checkmark != null) checkmark.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonText != null) buttonText.text = $"<s>{originalText}<s>";
        if (checkmark != null) checkmark.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonText != null) buttonText.text = originalText;
        if (checkmark != null) checkmark.SetActive(false);
    }
}
