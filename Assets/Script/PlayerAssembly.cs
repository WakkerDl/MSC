using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerAssembly : MonoBehaviour
{
    public CarSeat carSeat;
    private CarPart currentPart = null;
    public TextMeshProUGUI itemNameText;

    void Start()
    {
        carSeat = FindObjectOfType<CarSeat>();
    }
    void Update()
    {
        if (carSeat != null && carSeat.isSitting)
        {
            if (itemNameText != null) itemNameText.text = "";
            return;
        }

        UpdateUI();
        ScrollItem();

        if (currentPart != null)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                DropItem();
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                PickUpItem();
            }
        }
    }

    void PickUpItem()
    {
        RaycastHit hit;
        int itemLayerMask = LayerMask.GetMask("Item");

       if (Physics.Raycast(transform.position, transform.forward, out hit, 4.0f, itemLayerMask))
        {
            CarPart part = hit.collider.GetComponentInParent<CarPart>();
            if (part != null)
            {
                if (part.isInstalled)
                {
                    part.isInstalled = false;

                    if (part.col != null)
                    {
                        part.col.enabled = true;
                        part.rb.isKinematic = false;
                        part.rb.detectCollisions = true;
                    }

                    if (part.currentZone != null)
                    {
                        if (part.currentZone.carBodyRigidbody != null && part.rb != null)
                        {
                            part.currentZone.carBodyRigidbody.mass -= part.rb.mass;
                        }

                        Suspension susp = part.currentZone.GetComponent<Suspension>();
                        if (susp != null) susp.SetWheelVisual(null);

                        part.currentZone.isOccupied = false;
                        part.currentZone.partInZone = null;
                        part.currentZone = null;
                    }
                }

                currentPart = part;
                currentPart.isHeldInHands = true;
                part.transform.SetParent(transform);

                if (currentPart.col != null)
                {
                    currentPart.col.isTrigger = true;
                }

                if (currentPart.rb != null)
                {
                    currentPart.rb.isKinematic = true;
                }
            }
        }
    }

    void DropItem()
    {
        currentPart.isHeldInHands = false;

        // Если деталь поднесена к зоне установки — сразу примагничиваем БЕЗ включения столкновений!
        if (currentPart.currentZone != null)
        {
            currentPart.currentZone.PartSnap();
            currentPart = null;
            return; 
        }

        // Твёрдый коллайдер включаем ТОЛЬКО если бросаем деталь на пол/стол
        if (currentPart.col != null)
        {
            currentPart.col.enabled = true;
            currentPart.col.isTrigger = false;
        }

        currentPart.transform.SetParent(null);
        if (currentPart.rb != null)
        {
            currentPart.rb.isKinematic = false;
        }
        if (currentPart != null && Input.GetMouseButtonDown(1))
        {
            currentPart.rb.AddForce(transform.forward * 5, ForceMode.Impulse);
        }
        currentPart = null;
    }

    void UpdateUI()
    {
        if (itemNameText == null) return;

        // 1. Если деталь уже в руках — показываем её название
        if (currentPart != null)
        {
            itemNameText.text = currentPart.partData != null ? currentPart.partData.itemName : "";
            return;
        }

        // 2. Если руки пустые — проверяем лучем, на какую деталь смотрим
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 3.0f, ~0, QueryTriggerInteraction.Ignore))
        {
            CarPart part = hit.collider.GetComponentInParent<CarPart>();
            if (part != null && part.partData != null)
            {
                itemNameText.text = part.partData.itemName;
                return;
            }
        }

        // 3. Если ни на что не смотрим — очищаем текст
        itemNameText.text = "";
    }

    void ScrollItem()
    {
        if(currentPart == null)
        {
            return;
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if(Mathf.Abs(scroll) > 0.001)
        {
            currentPart.transform.Rotate(transform.right, scroll * 100, Space.World);
        }
    }
}