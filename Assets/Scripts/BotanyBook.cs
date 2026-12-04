using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class BotanyBook : MonoBehaviour
{
    public static BotanyBook Instance { get; private set;}
    public GameObject bookPanel;
    public TextMeshProUGUI plantNameText;
    public Image plantPicture;
    public TextMeshProUGUI appearanceText;
    public TextMeshProUGUI makesText;
    public TextMeshProUGUI pageNumberText;
    public Button nextButton;
    public Button prevButton;
    public List<PlantData> plantPages = new List<PlantData>();
    private int currentPage = 0;
    public bool isBookOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (bookPanel != null) bookPanel.SetActive(false);
        UpdatePage();
        isBookOpen = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (bookPanel != null && bookPanel.activeSelf) CloseBook();
            else OpenBook();
        }
    }

    // Update is called once per frame
    public void OpenBook()
    {
        if (bookPanel != null)
        {
            bookPanel.SetActive(true);
            currentPage = 0;
            UpdatePage();
            isBookOpen = true;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;
        }
    }
    
    public void CloseBook()
    {
        if (bookPanel != null) bookPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isBookOpen = false;
        Time.timeScale = 0f;
    }

    public void NextPage()
    {
        if (currentPage < plantPages.Count - 1)
        {
            currentPage++;
            UpdatePage();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdatePage();
        }
    }

    private void UpdatePage()
    {
        if (plantPages.Count == 0) return;

        PlantData current = plantPages[currentPage];

        if (plantNameText != null) plantNameText.text = current.plantName;
        if (plantPicture != null) plantPicture.sprite = current.plantImage;
        if (appearanceText != null) appearanceText.text = $"<b>Appearance:</b>\n{current.appearanceDescription}";
        if (makesText != null) makesText.text = $"<b>Used To Make:</b>\n{current.makesDescription}";
        if (pageNumberText != null) pageNumberText.text  = $"Page {currentPage + 1} / {plantPages.Count}"; 

        if (prevButton != null) prevButton.interactable = currentPage > 0;
        if (nextButton != null) nextButton.interactable = currentPage < plantPages.Count -1;
    } 
}
