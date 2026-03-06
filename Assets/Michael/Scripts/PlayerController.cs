using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float playerSpeed;
    public float playerSprintSpeed;
    public float jumpHeight = 2f;
    Vector3 velocity;
    public float gravity = -9.81f;
    public CharacterController controller;

    public Transform groundcheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    bool isGrounded;

    Transform playerCamera;
    bool pressedCAlready = false;
    private void Awake()
    {
        playerCamera = GameObject.FindGameObjectWithTag("PlayerCamera").GetComponent<Transform>();
    }
    void Update()
    {
        isGrounded = Physics.CheckSphere
            (groundcheck.position, groundDistance, groundMask);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * playerSpeed * Time.deltaTime);
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            controller.Move(move * playerSprintSpeed * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            PressedCButton();
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    void PressedCButton()
    {
        if (!pressedCAlready)
        {
            playerSpeed = playerSpeed / 2;
            playerSprintSpeed = playerSprintSpeed / 2;
            jumpHeight = jumpHeight / 2;

            playerCamera.transform.position = new Vector3(playerCamera.transform.position.x,
            playerCamera.transform.position.y -0.5f, playerCamera.transform.position.z);
            pressedCAlready = true;
        }
        else
        {
            playerSpeed = playerSpeed * 2;
            playerSprintSpeed = playerSprintSpeed * 2;
            jumpHeight = jumpHeight * 2;
            playerCamera.transform.position = new Vector3(playerCamera.transform.position.x,
            playerCamera.transform.position.y +0.5f, playerCamera.transform.position.z);
            pressedCAlready = false;
        }
    }
}
