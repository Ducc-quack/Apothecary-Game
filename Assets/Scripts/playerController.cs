using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class playerController : MonoBehaviour
{

    public Camera playerCamera;

    public float walkSpeed = 6f;
    public float lookSpeed = 21f;
    public float lookXLimit = 45f;
    public float gravity = -10f;
    public float jumpHeight = 1.5f;
    public bool spacePressed;


    public LayerMask groundLayer;
    private bool Focused;
    private bool Grounded;

    private float yRotation = 0f;
    private float xRotation = 0f;

    private Vector3 velocity;
    private CharacterController characterController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Focused = true;
    }

    public void OnJump(InputAction.CallbackContext context)
    {
       if (context.performed && Grounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            spacePressed = true;
        }
        else
        {
            spacePressed = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (BotanyBook.Instance != null && BotanyBook.Instance.isBookOpen) return;
        if (GrindingMinigameUI.IsMinigameOpen) return;
        if(Time.timeScale == 0f) return;

        Cursor.lockState = Focused ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = Focused ? false : true;

        
        Grounded = characterController.isGrounded || Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);
        
        float mouseX = Input.GetAxisRaw("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxisRaw("Mouse Y") * lookSpeed;
                

        yRotation -= mouseX;
        xRotation += mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        if (Focused == true)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(-xRotation, 0f, 0f);

        }
        transform.Rotate(Vector3.up * mouseX);

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * moveX + transform.forward * moveZ).normalized;
        characterController.Move(move * walkSpeed * Time.deltaTime);

        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f, groundLayer);


        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        characterController.Move(velocity * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Focused = false;
        }
        else
        {
            Focused = true;
        }
    }
}
