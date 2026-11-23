using UnityEngine;

public class CarPart : MonoBehaviour
{
    public ItemData partData; // Ссылка на паспорт детали (Scriptable Object)
    
    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider col;
    [HideInInspector] public bool isInstalled = false;
    [HideInInspector] public CarSnapZone currentZone = null;
    [HideInInspector] public bool isHeldInHands = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }
}
