using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class PlayerTextBox : MonoBehaviour
{
    public static PlayerTextBox Instance {get; private set;}

    public GameObject thoughtBox;
    public TextMeshProUGUI thoughtText;
    public float displayDuration = 4f;

    private Coroutine hideCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (thoughtBox != null) thoughtBox.SetActive(false);
    }

    // Update is called once per frame
    public void ShowThought(string message)
    {
        if (thoughtBox == null || thoughtText == null) return;

        thoughtText.text = message;
        thoughtBox.SetActive(true);

        if (hideCoroutine != null) StopCoroutine(hideCoroutine);
        hideCoroutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(displayDuration);
        thoughtBox.SetActive(false); 
    }
}
