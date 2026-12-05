using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScene : MonoBehaviour
{
    public GameObject endPanel;
    public GameObject interactCanvas;
    private bool isShowing = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (endPanel != null) endPanel.SetActive(false);
    }

    // Update is called once per frame
    private void Update()
    {
        if (isShowing && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            ReturnToMenu();
        }
    }
    
    public void ShowEndScreen()
    {
        if (endPanel != null) endPanel.SetActive(true);
        if (interactCanvas != null) interactCanvas.SetActive(false);
        isShowing = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
