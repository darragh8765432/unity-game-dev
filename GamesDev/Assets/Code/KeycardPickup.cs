using UnityEngine;

public class KeycardPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        KeycardInventory inventory =
            other.GetComponentInParent<KeycardInventory>();

        if (inventory != null)
        {
            inventory.hasKeycard = true;

            Debug.Log("Keycard collected!");

            Destroy(gameObject);
        }
    }
}