using UnityEngine;
using System.Collections.Generic;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance {get; private set;}
    private HashSet<string> completedQuestIds = new HashSet<string>();
    public List<MailData> activeQuests = new List<MailData>();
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
       Debug.Log($"Quest Accepted: {mail.MailName} -> Craft {mail.RequestedMedicine.name}. Active Quests: {activeQuests.Count}");
    }

    public void CompleteQuest(MailData mail)
    {
        if (activeQuests.Contains(mail))
        {
            activeQuests.Remove(mail);
            Debug.Log($"Quest Completed: {mail.MailName} -> Craft {mail.RequestedMedicine.name}. Active Quests: {activeQuests.Count}");
        }
    }
}
