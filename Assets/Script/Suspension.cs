using UnityEngine;

public class Suspension : MonoBehaviour
{
    [Header("Ссылки")]
    public LayerMask groundLayer;

    [Header("Подвеска")]
    public float spring = 25000f;
    public float damper = 3500f;
    public float wheelRadius = 0.35f;
    public float suspensionTravel = 0.3f;

    [Header("Шина")]
    public float lateralStiffness = 4000f;
    public float rollingResistance = 15f;
    public float friction = 1.5f;

    [Header("Тормоза")]
    public float brakeStrength = 10000f;
    public float handbrakeStrength = 18000f;

    [Header("Роль колеса")]
    public bool steerable;
    public bool driveWheel;
    public bool handbrakeWheel;

    [HideInInspector] public float steerAngle;
    [HideInInspector] public float springForce;
    [HideInInspector] public bool isGrounded;
    [HideInInspector] public Vector3 groundPoint;
    [HideInInspector] public Vector3 groundNormal;
    [HideInInspector] public Transform wheelVisual;

    private Rigidbody rb;
    public CarSnapZone snapZone;

    void Start()
    {
        rb = GetComponentInParent<Rigidbody>();
        snapZone = GetComponent<CarSnapZone>();
    }

    public void SetWheelVisual(Transform w) { wheelVisual = w; }

    void FixedUpdate()
    {
        // Если колесо не установлено — подвеска не работает
        if (snapZone == null || snapZone.partInZone == null || !snapZone.partInZone.isInstalled)
        {
            isGrounded = false;
            return;
        }

        Vector3 pos = transform.position;
        float rayLen = suspensionTravel + wheelRadius;

        // ИСПРАВЛЕНИЕ 1: Луч бьет по локальному низу машины (-transform.up)
        isGrounded = Physics.Raycast(pos, -rb.transform.up, out RaycastHit hit,
            rayLen, groundLayer, QueryTriggerInteraction.Ignore);

        Debug.DrawRay(pos, -rb.transform.up * rayLen, isGrounded ? Color.green : Color.red);

        if (!isGrounded)
        {
            // Если колесо в воздухе, опускаем модельку на максимальный ход подвески
            if (wheelVisual != null)
                wheelVisual.localPosition = new Vector3(0, -suspensionTravel, 0);
            return;
        }

        groundPoint = hit.point;
        groundNormal = hit.normal;

        float compression = Mathf.Clamp(rayLen - hit.distance, 0f, suspensionTravel);
        springForce = spring * compression;

        float suspVel = Vector3.Dot(rb.GetPointVelocity(pos), rb.transform.up);
        float force = Mathf.Max(0f, springForce - damper * suspVel);

        // ИСПРАВЛЕНИЕ 2: Толкаем машину вдоль стойки подвески (transform.up)
        rb.AddForceAtPosition(rb.transform.up * force, pos);

        // ИСПРАВЛЕНИЕ 3: Двигаем визуал колеса только локально по Y, не ломая поворот
        if (wheelVisual != null)
        {
            float visualY = -(hit.distance - wheelRadius);
            wheelVisual.localPosition = new Vector3(0, visualY, 0);
        }
    }

    public void ApplyTireForces(float motorForce, float brakeInput, float handbrakeInput)
    {
        if (!isGrounded || snapZone == null || snapZone.partInZone == null || !snapZone.partInZone.isInstalled)
            return;

        // Поворачиваем вектор вперед на угол руля
        Vector3 wheelForward = Quaternion.AngleAxis(steerAngle, rb.transform.up) * rb.transform.forward;
        Vector3 fwd = Vector3.ProjectOnPlane(wheelForward, groundNormal).normalized;
        Vector3 right = Vector3.Cross(groundNormal, fwd).normalized;

        Vector3 vel = rb.GetPointVelocity(groundPoint);
        float latVel = Vector3.Dot(vel, right);
        float lonVel = Vector3.Dot(vel, fwd);

        // Минимальный порог сцепления, чтобы машина не буксовала на месте на старте
        float maxForce = Mathf.Max(2000f, springForce) * friction;

        // Боковое сцепление (держит машину в повороте)
        float latF = Mathf.Clamp(-latVel * lateralStiffness, -maxForce, maxForce);

        // Сопротивление качению + газ
        float lonF = -lonVel * rollingResistance + motorForce;

        // Тормоза
        float brake = brakeInput * brakeStrength + (handbrakeWheel ? handbrakeInput * handbrakeStrength : 0f);
        if (brake > 0f && Mathf.Abs(lonVel) > 0.05f)
            lonF -= Mathf.Sign(lonVel) * brake;

        lonF = Mathf.Clamp(lonF, -maxForce, maxForce);

        rb.AddForceAtPosition(right * latF, groundPoint);
        rb.AddForceAtPosition(fwd * lonF, groundPoint);
    }
}
