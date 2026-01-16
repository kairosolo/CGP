using System;
using TMPro;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI promptText;

    public float pickupDistance = 3f;
    public float throwForce = 15f;
    public LayerMask pickupLayer;

    private GameObject heldObject = null;
    private Camera playerCamera;
    private bool hasItem;

    private void Start()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        HandleRaycast();

        if (heldObject != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                ThrowItem();
            }
            else if (Input.GetKeyUp(KeyCode.E))
            {
                DropItem();
            }
        }
    }

    private void HandleRaycast()
    {
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupDistance, pickupLayer))
        {
            if (Input.GetKeyDown(KeyCode.E) && heldObject == null)
            {
                PickupItem(hit.collider.gameObject);
            }

            promptText.text = !hasItem ? "Hold 'E' to carry" : "LMB to Throw / Release E to Drop";
        }
        else
        {
            promptText.text = hasItem ? "LMB to Throw / Release E to Drop" : "";
        }
    }

    private void PickupItem(GameObject item)
    {
        heldObject = item;
        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.None;
        }

        item.transform.SetParent(playerCamera.transform);
        item.transform.localPosition = new Vector3(0, 0f, 1.5f);
        item.transform.localRotation = Quaternion.identity;

        hasItem = true;
    }

    private void ThrowItem()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        heldObject.transform.SetParent(null);
        hasItem = false;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.AddForce(playerCamera.transform.forward * throwForce, ForceMode.Impulse);
        }

        heldObject = null;
    }

    private void DropItem()
    {
        if (heldObject == null) return;

        Rigidbody rb = heldObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        heldObject.transform.SetParent(null);
        heldObject = null;
        hasItem = false;
    }
}