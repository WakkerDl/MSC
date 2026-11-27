using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float playerSpeed = 3.0f;
    public float crouchSpeed = 1.5f;
    private float gravity = -9.81f;

    public KeyCode crouchKey = KeyCode.LeftControl;
    public float standingHeight = 2.0f;
    public float crouchHeight = 1.5f;
    public float crouchSmooth = 10f;

    public Transform playerCamera;
    public float standingCameraY = 0.7f;
    public float crouchCameraY = 0.1f;

    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isCrouching = false;

    void Start()
    {
        controller = gameObject.AddComponent<CharacterController>();
        controller.height = standingHeight;

        if (playerCamera != null)
        {
            standingCameraY = playerCamera.localPosition.y;
        }
    }

    void Update()
    {
        HandleCrouch();

        float currentSpeed = isCrouching ? crouchSpeed : playerSpeed;
        Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        controller.Move(move * Time.deltaTime * currentSpeed);

        if (controller.isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = -2f;
        }

        playerVelocity.y += gravity * Time.deltaTime;
        controller.Move(playerVelocity * Time.deltaTime);
    }

    private void HandleCrouch()
    {
        bool wantsToCrouch = Input.GetKey(crouchKey);

        if (wantsToCrouch)
        {
            isCrouching = true;
        }
        else if (isCrouching)
        {
            // Проверяем, нет ли над головой кузова машины перед тем как встать
            float checkDistance = standingHeight - crouchHeight;
            Vector3 rayStart = transform.position + Vector3.up * (crouchHeight * 0.5f);
            if (!Physics.SphereCast(rayStart, controller.radius * 0.9f, Vector3.up, out _, checkDistance))
            {
                isCrouching = false;
            }
        }

        float targetHeight = isCrouching ? crouchHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchSmooth);
        controller.center = new Vector3(0f, -(standingHeight - controller.height) * 0.5f, 0f);

        if (playerCamera != null)
        {
            float targetCamY = isCrouching ? crouchCameraY : standingCameraY;
            Vector3 camPos = playerCamera.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetCamY, Time.deltaTime * crouchSmooth);
            playerCamera.localPosition = camPos;
        }
    }
}
