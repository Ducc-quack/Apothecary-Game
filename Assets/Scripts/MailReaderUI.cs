using UnityEngine;
using TMPro;

public class MailReaderUI : MonoBehaviour
{
    public static MailReaderUI Instance;
    public GameObject letterPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI messageText;
    public MailData scholarshipMail;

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

        if (mail == scholarshipMail && PlayerTextBox.Instance != null)
        {
            PlayerTextBox.Instance.ShowThought("I'd need around $200 for the train ticket there");
            InventoryManager.Instance.ConsumeSingleMail(mail);
        }
        
        if (mail.isQuestRequest && mail.RequestedMedicine != null && InventoryManager.Instance != null)
        {
            if (InventoryManager.Instance.ConsumeSingleMail(mail))
            {
                QuestManager.Instance?.AcceptQuest(mail);
            }
        }
    }
}
