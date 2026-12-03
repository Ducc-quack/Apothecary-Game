using UnityEngine;
using System;

public class Mail : MonoBehaviour, IInteracter, ISleeper
{
    public MailData[] allMailData;
    public MailData[] TodaysMail;
    public bool HasMail => TodaysMail != null && TodaysMail.Length > 0;
    public void Sleep()
    {
        if (allMailData == null || allMailData.Length == 0) return;
        int MailAmountToday = UnityEngine.Random.Range(1,4);
        TodaysMail = new MailData[MailAmountToday];

        for (int i = 0; i < MailAmountToday; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, allMailData.Length);
            TodaysMail[i] = allMailData[randomIndex];
        }
    }

    public void Interact()
    {
        if (!HasMail || InventoryManager.Instance == null) return;
        
        foreach (MailData mail in TodaysMail)
        {
            if (mail != null)
            {
                InventoryManager.Instance.AddMail(mail);
            }
        }
        TodaysMail = Array.Empty<MailData>();
    }
    public string GetInteractText()
    {
        return (HasMail ? "Grab Mail" : "No Mail Left");
    }
}
