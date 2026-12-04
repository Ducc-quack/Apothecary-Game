using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class GrindingMinigameUI : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    public GameObject minigamePanel;
    public RectTransform pestleRect;
    public RectTransform bowlCenter;
    public Slider progressBar;
    public Image herb1Image;    
    public Image herb2Image;    
    public Image herb3Image;

    public float maxBowlRadius = 80f;
    public float grindDistanceNeeded = 1500f;

    private float currentGrindAmount = 0f;
    private Vector2 lastDragPos;
    private Action onGrindCompleteCallback;

    public static bool IsMinigameOpen = false;

    public void StartMinigame(Sprite herb1, Sprite herb2, Sprite herb3, Action onComplete)
    {
        IsMinigameOpen = true;

        onGrindCompleteCallback = onComplete;
        currentGrindAmount = 0f;

        if (progressBar != null) progressBar.value = 0f;
        if (pestleRect != null && bowlCenter != null) pestleRect.position = bowlCenter.position;

        SetupHerbImage(herb1Image, herb1);
        SetupHerbImage(herb2Image, herb2);
        SetupHerbImage(herb3Image, herb3);

        minigamePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        lastDragPos = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (pestleRect == null || bowlCenter == null) return;

        Vector2 offsetFromBowl = eventData.position - (Vector2)bowlCenter.position;
        offsetFromBowl = Vector2.ClampMagnitude(offsetFromBowl, maxBowlRadius);
        pestleRect.position = (Vector2)bowlCenter.position + offsetFromBowl;

        float movementDelta = Vector2.Distance(eventData.position, lastDragPos);
        lastDragPos = eventData.position;

        currentGrindAmount += movementDelta;
        if (progressBar != null) progressBar.value = Mathf.Clamp01(currentGrindAmount / grindDistanceNeeded);

        float progress = Mathf.Clamp01(currentGrindAmount / grindDistanceNeeded);
        float remainingScale = 1f - progress;

        if (herb1Image != null) herb1Image.transform.localScale = Vector3.one * remainingScale;
        if (herb2Image != null) herb2Image.transform.localScale = Vector3.one * remainingScale;
        if (herb3Image != null) herb3Image.transform.localScale = Vector3.one * remainingScale;

        if (currentGrindAmount >= grindDistanceNeeded)
        {
            FinishMinigame();
        }
    }

    private void FinishMinigame()
    {
        IsMinigameOpen = false;
        minigamePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        onGrindCompleteCallback?.Invoke();
    }
    
    public void CancelMinigame()
    {
        IsMinigameOpen = false;
        minigamePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetupHerbImage(Image img, Sprite sprite)
    {
        if (img == null) return;
        img.sprite = sprite;
        img.transform.localScale = Vector3.one;
        img.gameObject.SetActive(sprite != null);
    }
}