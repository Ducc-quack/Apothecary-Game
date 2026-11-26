using UnityEngine;
using TMPro;
public class InteractMessage : MonoBehaviour
{

    public TextMeshProUGUI messageText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ShowMessage(string newMessage)
    {
        messageText.text = newMessage;
        Debug.Log("Message Shown");
    }

    // Update is called once per frame
    public void ClearMessage()
    {
        messageText.text = "";
        Debug.Log("Message Cleared");
    }
}
