using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class QuestManager : MonoBehaviour
{
    public TextMeshPro clipboardText;
    public Slider moneySlider;
    public int currentMoney = 0;
    public int maxMoney = 200;
    public static QuestManager Instance {get; private set;}
    private HashSet<string> completedQuestIds = new HashSet<string>();
    public List<MailData> activeQuests = new List<MailData>();
    public List<MailData> completedQuests = new List<MailData>();
    public EndScene EndScene;

    private void Start()
    {
        if (moneySlider != null)
        {
            moneySlider.minValue = 0;
            moneySlider.maxValue = maxMoney;
            moneySlider.value = currentMoney;
        }
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void AcceptQuest(MailData mail)
    {
        if (mail == null || !mail.isQuestRequest || mail.RequestedMedicine == null) return;
       
       activeQuests.Add(mail);
       UpdateClipboard();
       Debug.Log($"Quest Accepted: {mail.MailName} -> Craft {mail.RequestedMedicine.name}. Active Quests: {activeQuests.Count}");
    }

    public void CompleteQuest(MailData mail)
    {
        if (activeQuests.Contains(mail))
        {
            activeQuests.Remove(mail);
            completedQuests.Add(mail);
            int reward = UnityEngine.Random.Range(17, 24);
            AddMoney(reward);
            UpdateClipboard();
            Debug.Log($"Quest Completed: {mail.MailName} -> Craft {mail.RequestedMedicine.name}. Active Quests: {activeQuests.Count}");
        }
    }

    public void ClearCompletedQuests()
    {
        completedQuests.Clear();
        UpdateClipboard();
        Debug.Log("Cleared completed quests on sleep");
    }

    public void AddMoney(int amount)
    {
        currentMoney = Mathf.Clamp(currentMoney + amount, 0, maxMoney);
        if (moneySlider != null)
        {
            moneySlider.value = currentMoney;
        }

        if (currentMoney >= maxMoney && EndScene != null)
        {
            EndScene.ShowEndScreen();
        }
    }

    private void UpdateClipboard()
    {
        if (clipboardText == null) return;

        string text ="";

        foreach (MailData mail in activeQuests)
        {
            text += $"-{mail.MailName}: Craft {mail.RequestedMedicine.itemName}\n";
        }

        foreach (MailData mail in completedQuests)
        {
            text += $"<s>- {mail.MailName}: Craft {mail.RequestedMedicine.itemName}</s>\n";
        }

        clipboardText.text = text;
    }
}
