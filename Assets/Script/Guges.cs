using UnityEngine;

public class Guges : MonoBehaviour
{
    public Rigidbody carRb;
    public float maxSpeed = 220f;
    public float maxAngle = 271f;
    public float smoothSpeed = 12f; // Плавность хода стрелки

    private Quaternion startRot;
    private float currentAngle = 0f;

    void Start()
    {
        startRot = transform.localRotation;
    }

    void Update()
    {
        if (carRb == null) return;

        float speedKmh = carRb.velocity.magnitude * 3.6f;
        float targetAngle = Mathf.Lerp(0f, maxAngle, (speedKmh - 20f) / (maxSpeed - 20f));

        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * smoothSpeed);
        transform.localRotation = startRot * Quaternion.AngleAxis(currentAngle, Vector3.right);
    }
}
