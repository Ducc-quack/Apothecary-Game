using UnityEngine;

public class PlayerInteracter : MonoBehaviour
{
    public Transform interacterSource;
    public float interactRange;
    public KeyCode interactKey = KeyCode.E;
    public Door DoorInstance;
    public Cube CubeInstance;

    public InteractMessage interactMessage; 

    public LayerMask InteractableLayer;
    // Update is called once per frame

    private void Awake()
    {
    }

    void Update()
    {
        Ray ray = new Ray(interacterSource.position, interacterSource.forward);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, interactRange, InteractableLayer))
        {
            if (hitInfo.collider.TryGetComponent(out IInteracter interactObj))
            {
                interactMessage.ShowMessage(interactObj.GetInteractText());
                if (Input.GetKeyDown(interactKey))
                {
                interactObj.Interact();
                }
                return;
            }
        }
        interactMessage.ClearMessage();

    }
}

