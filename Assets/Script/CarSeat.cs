using UnityEngine;

public class CarSeat : MonoBehaviour
{
    public Transform seatPosition;
    public Transform exitPosition;

    public Transform playerCamera;

    public bool isSitting = false;

    private GameObject playerObject = null;
    private bool playerInZone = false;

    private Transform originalCameraParent = null;
    private Vector3 originalCameraLocalPosition;
    private Quaternion originalCameraLocalRotation;

    void Update()
    {
        if (!isSitting && playerInZone && Input.GetKeyDown(KeyCode.E))
        {
            EnterCar();
        }
        else if (isSitting && Input.GetKeyDown(KeyCode.E))
        {
            ExitCar();
        }
    }

    private void EnterCar()
    {
        if (playerObject == null || seatPosition == null || playerCamera == null)
        {
            return;
        }

        isSitting = true;
        playerInZone = false;

        originalCameraParent = playerCamera.parent;
        originalCameraLocalPosition = playerCamera.localPosition;
        originalCameraLocalRotation = playerCamera.localRotation;

        playerCamera.SetParent(seatPosition);
        playerCamera.localPosition = Vector3.zero;
        playerCamera.localRotation = Quaternion.identity;

        playerObject.SetActive(false);

        SimpleCarDrive controller = GetComponentInParent<SimpleCarDrive>();
        if (controller != null) controller.canDrive = true;

        MouseLook look = playerCamera.GetComponent<MouseLook>();
        if (look != null)
        {
            look.isInCar = true;
            look.ResetLook();
        }
    }

    private void ExitCar()
    {
        if (playerObject == null) return;

        if (exitPosition != null)
        {
            playerObject.transform.position = exitPosition.position;
            playerObject.transform.rotation = exitPosition.rotation;
        }
        else
        {
            playerObject.transform.position = transform.position;
        }

        playerObject.transform.localEulerAngles = new Vector3(0, playerObject.transform.localEulerAngles.y, 0);

        playerObject.SetActive(true);

        if (originalCameraParent != null)
        {
            playerCamera.SetParent(originalCameraParent);
            playerCamera.localPosition = originalCameraLocalPosition;
            playerCamera.localRotation = originalCameraLocalRotation;
        }

        SimpleCarDrive controller = GetComponentInParent<SimpleCarDrive>();
        if (controller != null) controller.canDrive = false;

        MouseLook look = playerCamera.GetComponent<MouseLook>();
        if (look != null)
        {
            look.isInCar = false;
            look.ResetLook();
        }
        isSitting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isSitting) return;

        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            playerObject = other.gameObject;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            playerInZone = false;
            if (!isSitting) playerObject = null;
        }
    }
}