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
            Debug.LogError("Забыл назначить переменные в инспекторе CarSeat!");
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

        Debug.Log("Игрок сел в машину.");
    }

    private void ExitCar()
    {
        if (playerObject == null) return;

        playerObject.SetActive(true);

        if (exitPosition != null)
        {
            playerObject.transform.position = exitPosition.position;
            playerObject.transform.rotation = exitPosition.rotation;
        }
        else
        {
            playerObject.transform.position = transform.position;
        }

        if (originalCameraParent != null)
        {
            playerCamera.SetParent(originalCameraParent);
            playerCamera.localPosition = originalCameraLocalPosition;
            playerCamera.localRotation = originalCameraLocalRotation;
        }

        playerObject.transform.localEulerAngles = new Vector3(0, playerObject.transform.localEulerAngles.y, 0);

        SimpleCarDrive controller = GetComponentInParent<SimpleCarDrive>();
        if (controller != null) controller.canDrive = false;

        isSitting = false;
        Debug.Log("Игрок вышел из машины.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isSitting) return;

        if (other.CompareTag("Player"))
        {
            playerInZone = true;
            playerObject = other.gameObject;
            Debug.Log("Игрок у водительской двери. Нажми E, чтобы сесть.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            playerInZone = false;
            if (!isSitting) playerObject = null;
            Debug.Log("Игрок отошел от двери");
        }
    }
}