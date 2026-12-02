using UnityEngine;

public class Mail : MonoBehaviour, IInteracter
{
    public ItemData[] allMailData;
    public ItemData[] TodaysMail;
    public int MailAmount;
    public bool HasMail;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void NewDay()
    {
        int MailAmountToday = Random.Range(1,4);
        TodaysMail = new ItemData[MailAmountToday];

        for (int i = 0; i < MailAmountToday; i++)
        {
            int randomIndex = Random.Range(0, allMailData.Length);
            TodaysMail[i] = allMailData[randomIndex];
        }
    }

    // Update is called once per frame
    public void Interact()
    {
        if (!HasMail || InventoryManager.Instance != null) return;
        
        foreach (ItemData mail in TodaysMail)
        {
            if (mail != null)
            {
                InventoryManager.Instance.AddItem(mail, 1);
            }
        }
        TodaysMail = new ItemData[0];
    }
    public string GetInteractText()
    {
        return (HasMail ? "Grab Mail" : "No Mail Left");
    }
}
