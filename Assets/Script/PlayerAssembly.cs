using TMPro;
using Unity.VisualScripting.FullSerializer;
using UnityEditor.Callbacks;
using UnityEngine;

public class PlayerAssembly : MonoBehaviour
{
    private CarPart currentPart = null;
    public TextMeshProUGUI itemNameText;

    void Update()
    {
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

        if(Physics.Raycast(transform.position, transform.forward, out hit, 4.0f))
        {
            //Если деатль на земле
            if(hit.transform.TryGetComponent<CarPart>(out CarPart part) && hit.transform.gameObject.layer == LayerMask.NameToLayer("Item"))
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

                    if (part.currentZone.carBodyRigidbody != null && part.rb != null)
                    {
                        part.currentZone.carBodyRigidbody.mass -= part.rb.mass;
                    }

                    if (part.currentZone != null)
                    {
                        Suspension susp = part.currentZone.GetComponent<Suspension>();
                        if (susp != null) susp.SetWheelVisual(null);

                        part.currentZone.isOccupied = false;
                        part.currentZone.partInZone = null;
                        part.currentZone = null;
                    }
                }

                currentPart = part;
                currentPart.isHeldInHands = true;
                hit.transform.SetParent(transform);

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
        if(currentPart.col != null)
        {
            currentPart.col.enabled = true;
            currentPart.col.isTrigger = false;
        }

        currentPart.isHeldInHands = false;

        if (currentPart.currentZone != null)
        {
            currentPart.currentZone.PartSnap();
            currentPart = null;
            return; 
        }

        currentPart.transform.SetParent(null);
        if (currentPart.rb != null)
        {
            currentPart.rb.isKinematic = false;
        }
        if(currentPart != null && Input.GetMouseButtonDown(1))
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
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 3.0f))
        {
            if (hit.transform.TryGetComponent<CarPart>(out CarPart part) && part.partData != null)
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