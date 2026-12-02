using UnityEngine;

public class SimpleCarDrive : MonoBehaviour
{
    public CarSnapZone frontLeftZone;
    public CarSnapZone frontRightZone;
    public CarSnapZone rearLeftZone;
    public CarSnapZone rearRightZone;
    public CarSnapZone batteryZone;
    public CarSnapZone steeringWheelZone;
    public CarSnapZone handbrakeZone;
    public float handbrakeLiftAngle = 35f;
    private bool isHandbrakeOn = false;


    private Suspension frontLeftSuspension;
    private Suspension frontRightSuspension;
    private Suspension rearLeftSuspension;
    private Suspension rearRightSuspension;

    private Transform wheelFL;
    private Transform wheelFR;
    private Transform wheelRL;
    private Transform wheelRR;

    private Rigidbody carRb;

    public float maxTorque = 4000f;
    public float maxSteerAngle = 30f;
    public float wheelRadius = 0.35f;

    public bool canDrive = false;

    private float moveInput;
    private float steerInput;
    private float brakeInput;
    private float handbrakeInput;

    private float currentSteerAngle = 0f;
    private float wheelSpinAngle = 0f;

    public float handbrakePower = 0f;

    void Start()
    {
        carRb = GetComponent<Rigidbody>();
        carRb.centerOfMass = new Vector3(0f, -0.35f, 0.1f);

        frontLeftSuspension = frontLeftZone.GetComponent<Suspension>();
        frontRightSuspension = frontRightZone.GetComponent<Suspension>();
        rearLeftSuspension = rearLeftZone.GetComponent<Suspension>();
        rearRightSuspension = rearRightZone.GetComponent<Suspension>();
    }

    public void SetWheel(CarSnapZone zone, Transform wheelTransform)
    {
        if (zone == frontLeftZone)
        {
            wheelFL = wheelTransform;
            if (frontLeftSuspension != null) frontLeftSuspension.SetWheelVisual(wheelTransform);
        }
        else if (zone == frontRightZone)
        {
            wheelFR = wheelTransform;
            if (frontRightSuspension != null) frontRightSuspension.SetWheelVisual(wheelTransform);
        }
        else if (zone == rearLeftZone)
        {
            wheelRL = wheelTransform;
            if (rearLeftSuspension != null) rearLeftSuspension.SetWheelVisual(wheelTransform);
        }
        else if (zone == rearRightZone)
        {
            wheelRR = wheelTransform;
            if (rearRightSuspension != null) rearRightSuspension.SetWheelVisual(wheelTransform);
        }
    }

     void Update()
    {
        bool hasHandbrake = (handbrakeZone != null && handbrakeZone.isOccupied);
        if (!hasHandbrake) isHandbrakeOn = false;

        if (!canDrive)
        {
            moveInput = 0f;
            steerInput = 0f;
            brakeInput = 0f;
            handbrakeInput = isHandbrakeOn ? 1f : 0f;
            return;
        }

        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");

        if (hasHandbrake && Input.GetKeyDown(KeyCode.Space))
        {
            isHandbrakeOn = !isHandbrakeOn;
        }

        handbrakeInput = isHandbrakeOn ? 1f : 0f;

        if (batteryZone != null && !batteryZone.isOccupied) moveInput = 0f;
        if (steeringWheelZone != null && !steeringWheelZone.isOccupied) steerInput = 0f;
    }

    void FixedUpdate()
    {
        // Плавный поворот руля
        float targetSteer = steerInput * maxSteerAngle;
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteer, Time.fixedDeltaTime * 10f);

        if (frontLeftSuspension != null) frontLeftSuspension.steerAngle = currentSteerAngle;
        if (frontRightSuspension != null) frontRightSuspension.steerAngle = currentSteerAngle;

        Suspension[] allSuspensions = { frontLeftSuspension, frontRightSuspension, rearLeftSuspension, rearRightSuspension };
        
        int driveWheelsCount = 0;
        foreach (var susp in allSuspensions)
        {
            if (susp != null && susp.driveWheel) driveWheelsCount++;
        }

        float forcePerWheel = driveWheelsCount > 0 ? (maxTorque * moveInput) / driveWheelsCount : 0f;

        foreach (var susp in allSuspensions)
        {
            if (susp == null) continue;
            float motor = susp.driveWheel ? forcePerWheel : 0f;
            susp.ApplyTireForces(motor, brakeInput, handbrakeInput);
        }

        // ИСПРАВЛЕНИЕ: Чистое локальное вращение и поворот без конфликта осей
        float carSpeed = Vector3.Dot(carRb.velocity, transform.forward);
        wheelSpinAngle += (carSpeed / wheelRadius) * Mathf.Rad2Deg * Time.fixedDeltaTime;

        UpdateWheelVisual(wheelFL, currentSteerAngle, wheelSpinAngle);
        UpdateWheelVisual(wheelFR, currentSteerAngle, wheelSpinAngle);
        UpdateWheelVisual(wheelRL, 0f, wheelSpinAngle);
        UpdateWheelVisual(wheelRR, 0f, wheelSpinAngle);

        if(steeringWheelZone != null && steeringWheelZone.isOccupied && steeringWheelZone.partInZone != null && canDrive != false)
        {
            steeringWheelZone.partInZone.transform.localRotation = Quaternion.Euler(currentSteerAngle * 12f, 0f, 0f);
        }

        if (handbrakeZone != null && handbrakeZone.isOccupied && handbrakeZone.partInZone != null)
        {
            float targetAngle = isHandbrakeOn ? handbrakeLiftAngle : 0f;
            Quaternion targetRot = Quaternion.Euler(targetAngle, 0f, 0f);
            handbrakeZone.partInZone.transform.localRotation = Quaternion.Lerp(
                handbrakeZone.partInZone.transform.localRotation,
                targetRot,
                Time.fixedDeltaTime * 10f
            );
        }

        if (isHandbrakeOn && Mathf.Abs(moveInput) < 0.05f && carRb.velocity.magnitude < 0.25f)
        {
            carRb.drag = 20f;
        }
        else
        {
            carRb.drag = 0;
        }
            }

    private void UpdateWheelVisual(Transform wheel, float steer, float spin)
    {
        if (wheel != null)
        {
            // Сначала поворачиваем по Y (руль), затем крутим по X (движение)
            wheel.localRotation = Quaternion.Euler(0f, steer, 0f) * Quaternion.Euler(spin, 0f, 0f);
        }
    }
}
