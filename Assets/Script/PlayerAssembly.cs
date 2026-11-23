using UnityEngine;

public class PlayerAssembly : MonoBehaviour
{
    private CarPart currentPart = null;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if(currentPart != null)
            {
                DropItem();
            }
            else
            {
                PickUpItem();
            }
        }
    }

    void PickUpItem()
    {
        RaycastHit hit;

        if(Physics.Raycast(transform.position, transform.forward, out hit, 3.0f))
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
                        part.col.isTrigger = false;
                        part.rb.isKinematic = false;
                        part.rb.detectCollisions = true;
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

                if(currentPart.rb != null)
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
        currentPart = null;
    }
}