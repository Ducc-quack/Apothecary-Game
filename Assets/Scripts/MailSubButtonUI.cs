using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MailSubButtonUI : MonoBehaviour
{
    public Image mailIcon;
    public TextMeshProUGUI mailNameText;
    public TextMeshProUGUI amountText;
    public Button button;
    private MailData assignedMail;
    public GameObject countPanel;

    public void Setup(MailData mail, int amount)
    {
        assignedMail = mail;
        if (mailIcon != null) mailIcon.sprite = mail.icon;
        if (mailNameText != null) mailNameText.text = mail.MailName;
        if (amountText != null) amountText.text = amount > 1 ? amount.ToString() : "";
        if (countPanel != null) countPanel.SetActive(amount > 1);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
           MailReaderUI.Instance.OpenLetter(assignedMail);
           transform.parent.gameObject.SetActive(false);
        });
    }
}