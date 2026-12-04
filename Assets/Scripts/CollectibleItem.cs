using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleItem : MonoBehaviour
{
    private string m_Id;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Awake()
    {
        Vector3 p = transform.position;
        m_Id = $"{gameObject.scene.name}_{p.x:F2}_{p.y:F2}_{p.z:F2}";
    }

    private void Start()
    {
        if (GameState.CollectedItemIds.Contains(m_Id))
            Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;

        inventory.AddItem(m_Id);
        Destroy(gameObject);
    }
}