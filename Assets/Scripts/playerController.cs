using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Controller : MonoBehaviour
{

    public Camera playerCamera;

    public float walkSpeed = 6f;
    public float lookSpeed = 21f;
    public float lookXLimit = 45f;
    private float yRotation = 0f;
    private float xRotation = 0f;
    private Vector3 moveDirection = Vector3.zero;
    private float rotation = 0;
    private CharacterController characterController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;  
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        float mouseX = Input.GetAxisRaw("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxisRaw("Mouse Y") * lookSpeed;
        
        Vector3 moveDirection = new Vector3(moveX, 0f, moveY).normalized * walkSpeed * Time.deltaTime;
        

        yRotation -= mouseX;
        xRotation += mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;

            Cursor.visible = true;
        }
    }
}
