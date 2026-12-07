using System.Collections;
using System.Collections.Generic;
using UnityEditor.MPE;
using UnityEditor.PackageManager;
using UnityEngine;

public class HeadlightSwitch : MonoBehaviour
{
    public bool isOn = false; // Состояние кнопки
    public float pressAngle = 10f; // Градус поворота кнопки
    private CarPart carPart; // Ссылка на компонент деталей
    public CarSnapZone battaryZone; // Ссылка на аккумулятор
    public CarSnapZone leftZoneLight; // Ссылка на левую фару
    public CarSnapZone leftBulbZone; // Ссылка на лампочку
    public Light leftSpotLight; // Ссылка на источник света лампочки
    public CarSnapZone rightZoneLight; // Ссылка на правую фару
    public CarSnapZone rightBulbZone; // Ссылка на лампочку
    public Light rightSpotLight; // Ссылка на источник света лампочки
    public CarSnapZone dashboardZone;
    public Light lightDashboard;
    public Material dialMaterial;
    private Quaternion initialRotation; // Исходный угол поворота

    
    void OnDisable()
    {
        if (dialMaterial != null)
        {
            dialMaterial.DisableKeyword("_EMISSION");
        }
    }

    void Start()
    {
        carPart = GetComponent<CarPart>();
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        if (carPart != null && carPart.isInstalled == false) return;

        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;

            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, 3.0f))
            {
                if(hit.collider.gameObject == gameObject)
                {
                    isOn = !isOn;
                }
            }
        }

        bool hasPower = isOn && battaryZone != null && battaryZone.isOccupied;

        bool isLeftOn = hasPower && leftZoneLight != null && leftZoneLight.isOccupied && leftBulbZone != null && leftBulbZone.isOccupied;
        bool isRightOn = hasPower && rightZoneLight != null && rightZoneLight.isOccupied && rightBulbZone != null && rightBulbZone.isOccupied;
        bool isDashOn = hasPower && dashboardZone != null && dashboardZone.isOccupied;
        bool islightOn = hasPower && lightDashboard != null;
        
        if(leftSpotLight != null)
        {
            leftSpotLight.enabled = isLeftOn;
        }

        if(rightSpotLight != null)
        {
            rightSpotLight.enabled = isRightOn;
        }

        if(lightDashboard != null)
        {
            lightDashboard.enabled = islightOn;
        }

        if (dialMaterial != null)
        {
            if (isDashOn)
            {
                dialMaterial.EnableKeyword("_EMISSION");
            }
            else
            {
                dialMaterial.DisableKeyword("_EMISSION");
            }
        }
    }
}
