using UnityEngine;

public class Door : MonoBehaviour, IInteracter
{
    public bool isOpen;

    // Update is called once per frame
    public void Interact()
    {
        isOpen = !isOpen;
        if (isOpen == true)
        {
            transform.Rotate(0f, 90f, 0f);
            Debug.Log("Door Opened");
        }
        else
        {
            transform.Rotate(0f, -90f, 0f);
            Debug.Log("Door Closed");
        }
    }
        

    public string GetInteractText()
    {
        return isOpen ? "Close Door" : "Open Door";
    }

}



