using UnityEngine;
using System.Collections;
using TMPro;

public class playerSleep : MonoBehaviour, IInteracter, ISleeper
{
    public bool isSleeping;

    public CanvasGroup fadeCanvasGroup;
    public TextMeshProUGUI dayText;
    public Mail Mail;
    public int currentDay = 0;
    public float fadeDuration = 1f;
    public float blackScreenHoldTime = 1.5f;
    public ItemData mailItemData;

    private void Start()
    {
        Sleep();
        if (Mail != null && Mail.hasSentFirstDayMail)
        {
            Mail.Sleep();
        }
    }

    public void Sleep()
    {
        if (isSleeping) return;

        StartCoroutine(SleepSequence());

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.ClearCompletedQuests();
            PlantSpawner.Instance.SpawnDailyPlants();
        }
    }

    private IEnumerator SleepSequence()
    {
        isSleeping = true;
        dayText.text = "Day " + currentDay;

        yield return StartCoroutine(Fade(0f, 1f));

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.ClearAllMail(mailItemData);
        }
        Mail.Sleep();

        yield return new WaitForSeconds(0.5f);
        currentDay++;
        dayText.text = "Day " + currentDay;

        yield return StartCoroutine(Fade(1f, 0f));

        isSleeping = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / fadeDuration);
            yield return null;
        }
        fadeCanvasGroup.alpha = endAlpha;
    }

    // Update is called once per frame
    public void Interact()
    {
        Sleep();
    }

    public string GetInteractText()
    {
        return("Sleep?");
    }
}