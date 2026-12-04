
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    private ItemPickup nearbyItem;
    private DollInteraction nearbyDoll;

    private void Update()
    {
        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (nearbyDoll != null)
        {
            nearbyDoll.Interact();
            nearbyDoll = null;
            Debug.Log("Has encontrado la muñeca.");
            return;
        }

        if (nearbyItem != null)
        {
            nearbyItem.Interact();
            nearbyItem = null;
            Debug.Log("Interacción completada.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        ItemPickup item = other.GetComponent<ItemPickup>();
        DollInteraction doll = other.GetComponent<DollInteraction>();

        if (item != null)
        {
            nearbyItem = item;
            Debug.Log("Presiona E para recoger: " + item.itemData.name);
        }

        if (doll != null)
        {
            nearbyDoll = doll;
            Debug.Log("Presiona E para recoger la muñeca.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ItemPickup item = other.GetComponent<ItemPickup>();
        DollInteraction doll = other.GetComponent<DollInteraction>();

        if (item != null && nearbyItem == item)
            nearbyItem = null;

        if (doll != null && nearbyDoll == doll)
            nearbyDoll = null;
    }
}
