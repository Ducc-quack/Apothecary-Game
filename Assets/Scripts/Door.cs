using UnityEngine;

public class Door : MonoBehaviour, IInteracter
{
    public bool isOpen;

    public float openAngle = 90f;
    public float openSpeed = 5f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    } 
    // Update is called once per frame
    private void Update()
    {
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * openSpeed);
    }
    public void Interact()
    {
        isOpen = !isOpen;
    }
        

    public string GetInteractText()
    {
        return isOpen ? "Close Door" : "Open Door";
    }

}



