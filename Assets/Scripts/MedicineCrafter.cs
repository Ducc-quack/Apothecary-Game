using NUnit.Framework.Internal;
using UnityEngine;

public class MedicineCrafter : MonoBehaviour, IInteracter
{
    public GrindingMinigameUI grindingMinigame;

    public ItemData gingerData;
    public ItemData peppermintData;
    public ItemData turmericData;
    public ItemData chamomileData;
    public ItemData lavenderData;
    public ItemData headacheBalmData;
    public ItemData stomachacheBalmData;
    public ItemData painkillerBalmData;

    public void Interact()
    {
        if (QuestManager.Instance == null || QuestManager.Instance.activeQuests.Count == 0)
        {
            Debug.Log("No active medicine quests");
            return;
        }

        foreach (MailData quest in QuestManager.Instance.activeQuests)
        {
            ItemData thirdPlant = GetSpecificPlantFor(quest.RequestedMedicine);
            if (thirdPlant != null && HasIngredients(thirdPlant))
            {
                if (grindingMinigame != null)
                {
                    grindingMinigame.StartMinigame(
                        gingerData.icon,
                        peppermintData.icon,
                        thirdPlant.icon,
                        () => CraftMedicine(quest, thirdPlant)
                    );
                }
                else
                {
                    CraftMedicine(quest, thirdPlant);
                }
                return;
            }
        }

        Debug.Log("Missing required plants for your active quests!");
    }

    // Update is called once per frame
    public string GetInteractText()
    {
        if (QuestManager.Instance == null || QuestManager.Instance.activeQuests.Count == 0) return "No Active Medicine Quests";

        foreach (MailData quest in QuestManager.Instance.activeQuests)
        {
            ItemData thirdPlant = GetSpecificPlantFor(quest.RequestedMedicine);
            if (thirdPlant != null && HasIngredients(thirdPlant))
            {
                return $"Grind {quest.RequestedMedicine.name}";
            }
        }

        return "Need more plants";
    }

    private void CraftMedicine(MailData quest, ItemData thirdPlant)
    {
        if (!HasIngredients(thirdPlant)) return;

        InventoryManager.Instance.RemoveItem(gingerData, 1);
        InventoryManager.Instance.RemoveItem(peppermintData, 1);
        InventoryManager.Instance.RemoveItem(thirdPlant, 1);

        InventoryManager.Instance.AddItem(quest.RequestedMedicine, 1);
        QuestManager.Instance.CompleteQuest(quest);

        Debug.Log($"Finshed grinding {quest.RequestedMedicine.name}");
    }

    private ItemData GetSpecificPlantFor(ItemData medicine)
    {
        if (medicine == headacheBalmData) return turmericData;
        if (medicine == stomachacheBalmData) return chamomileData;
        if (medicine == painkillerBalmData) return lavenderData;
        return null;
    }

    private bool HasIngredients(ItemData thirdPlant)
    {
        return InventoryManager.Instance.HasItem(gingerData, 1) && InventoryManager.Instance.HasItem(peppermintData) && InventoryManager.Instance.HasItem(thirdPlant, 1);
    }
}
