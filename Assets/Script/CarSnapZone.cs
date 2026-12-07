using UnityEngine;

public class CarSnapZone : MonoBehaviour
{
    public ItemData parts;
    public bool isOccupied = false;
    public CarPart partInZone = null;
    public Rigidbody carBodyRigidbody;

    private void OnTriggerEnter(Collider other)
    {
        if (isOccupied)
        {
            return;
        }

        if(other.TryGetComponent<CarPart>(out CarPart part))
        {
            if (part.isInstalled)
            {
                return;
            }

            if(part.partData != null && part.partData.itemID == parts.itemID)
            {
                partInZone = part;

                part.currentZone = this;

            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (parts == null) return;

        if (other.TryGetComponent<CarPart>(out CarPart part))
        {
            if (partInZone == part && !part.isInstalled)
            {
                part.currentZone = null;
                partInZone = null;
            }
        }
    }

    public void PartSnap()
    {
        if (!partInZone)
        {
            return;
        }

        partInZone.transform.SetParent(transform);

        partInZone.transform.localPosition = Vector3.zero;
        partInZone.transform.localRotation = Quaternion.identity;
        
        if (partInZone.col != null)
        {
            partInZone.col.isTrigger = true;
        }

        if (partInZone.rb != null)
        {
            partInZone.rb.velocity = Vector3.zero;
            partInZone.rb.angularVelocity = Vector3.zero;
            partInZone.rb.isKinematic = true;

            // Добавление массы детали к кузову.
            if (carBodyRigidbody == null) carBodyRigidbody = GetComponentInParent<Rigidbody>();
            if (carBodyRigidbody != null)
            {
                carBodyRigidbody.mass += partInZone.rb.mass;
            }
        }

        partInZone.isInstalled = true;
        isOccupied = true;

        SimpleCarDrive carDrive = GetComponentInParent<SimpleCarDrive>();

        if (carDrive != null)
        {
            carDrive.SetWheel(this, partInZone.transform);
        }
    }
}