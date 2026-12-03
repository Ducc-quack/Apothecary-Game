using UnityEngine;
using TMPro;

public class MailReaderUI : MonoBehaviour
{
    public static MailReaderUI Instance;
    public GameObject letterPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;

    public void Awake()
    {
        Instance = this;
    }

    // Update is called once per frame
    public void OpenLetter(MailData mail)
    {
        titleText.text = mail.MailName;
        messageText.text = mail.Message;
        letterPanel.SetActive(true);
    }
}
