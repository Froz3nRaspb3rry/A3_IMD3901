using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
//dont know if there are all necessary, this was just taken from past project

public class playerMovement : NetworkBehaviour
{
    public float speed = 5f;
    public float mouseSensitivity = 2f;

    public CharacterController controller;
    public Transform cameraTransform;
    public Camera playerCamera;

    float xRotation = 0f;
    private float gravity = -9.81f;
    private Vector3 playerGravity;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            //turning off all camera components, without turning off the gameobject as things are parented to it
            playerCamera.gameObject.GetComponent<Camera>().enabled = false;
            playerCamera.gameObject.GetComponent<AudioListener>().enabled = false;
            playerCamera.gameObject.GetComponent<UniversalAdditionalCameraData>().enabled = false;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    // Update is called once per frame
    void Update()
    {

        if (!IsOwner)
        {
            return;
        }

        Vector2 moveInput = Keyboard.current != null ? new Vector2
            (
                (Keyboard.current.aKey.isPressed ? -1 : 0) + (Keyboard.current.dKey.isPressed ? 1 : 0),
                (Keyboard.current.sKey.isPressed ? -1 : 0) + (Keyboard.current.wKey.isPressed ? 1 : 0)
            ) : Vector2.zero;

        //movement
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y + transform.up * playerGravity.y;
        controller.Move(move * speed * Time.deltaTime);

        //gravity
        playerGravity.y += gravity * Time.deltaTime;

        //looking around
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    } 
}
