using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensivity = 200.0f;
    public Transform player;

    public bool isInCar = false;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);

        if (isInCar)
        {
            yRotation += mouseX;
            yRotation = Mathf.Clamp(yRotation, -110f, 110f);
            transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            if (player != null)
            {
                player.Rotate(Vector3.up * mouseX);
            }
        }
    }

    public void ResetLook()
    {
        xRotation = 0f;
        yRotation = 0f;
        transform.localRotation = Quaternion.identity;
    }
}
