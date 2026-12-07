using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public GameObject lightObject;
    public float interactDistance = 4f;
    public KeyCode interactKey = KeyCode.E;

    void Update()
    {
        if (lightObject == null) return;

        if (Input.GetKeyDown(interactKey) || Input.GetMouseButtonDown(0))
        {
            Camera cam = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
            if (cam == null) return;

            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    lightObject.SetActive(!lightObject.activeSelf);
                }
            }
        }
    }
}
