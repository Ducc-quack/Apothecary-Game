using UnityEngine;

public class Mail : MonoBehaviour, IInteracter, ISleeper
{
    public MailData[] allMailData;
    public MailData[] TodaysMail;
    public int MailAmount;
    public bool HasMail => TodaysMail != null && TodaysMail.Length > 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Sleep()
    {
        int MailAmountToday = Random.Range(1,4);
        TodaysMail = new MailData[MailAmountToday];

        for (int i = 0; i < MailAmountToday; i++)
        {
            int randomIndex = Random.Range(0, allMailData.Length);
            TodaysMail[i] = allMailData[randomIndex];
        }
    }

    // Update is called once per frame
    public void Interact()
    {
        if (!HasMail || InventoryManager.Instance == null) return;
        
        foreach (MailData mail in TodaysMail)
        {
            if (mail != null)
            {
                InventoryManager.Instance.AddItem(mail.itemData, 1);
            }
        }
        TodaysMail = new MailData[0];
    }
    public string GetInteractText()
    {
        return (HasMail ? "Grab Mail" : "No Mail Left");
    }
}
