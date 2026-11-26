using UnityEngine;
using UnityEngine.InputSystem;

public class gunpickup : MonoBehaviour
{
    public bullet gunScript;
    public Rigidbody rb;
    public BoxCollider coll;
    public Transform player, gunContainer, fpsCam;

    public float pickuprange;
    public float dropforwardforce, dropupwardforce;

    public bool equipped;
    public static bool slotfull;

    private void Update()
    {
        Vector3 distanceToPlayer = player.position - transform.position;

        if (!equipped && !slotfull && distanceToPlayer.magnitude <= pickuprange &&
            Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Pickup();
        }

        if (equipped && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            Drop();
    }

    private void Pickup()
    {
        equipped = true;
        slotfull = true;

        rb.isKinematic = true;
        coll.isTrigger = true;
        gunScript.enabled = true;

        transform.SetParent(gunContainer);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    private void Drop()
    {
        equipped = false;
        slotfull = false;

        transform.SetParent(null);
        rb.isKinematic = false;
        coll.isTrigger = false;
        gunScript.enabled = false;

        rb.AddForce(fpsCam.forward * dropforwardforce, ForceMode.Impulse);
        rb.AddForce(fpsCam.up * dropupwardforce, ForceMode.Impulse);
    }
}
