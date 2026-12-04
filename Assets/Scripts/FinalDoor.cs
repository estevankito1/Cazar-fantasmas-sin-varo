using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class FinalDoor : MonoBehaviour
{

    [SerializeField] private Renderer doorRenderer;
    [SerializeField] private Color lockedColor = Color.red;
    [SerializeField] private Color unlockedColor = Color.green;

    private PlayerInventory m_Inventory;
    private bool m_Unlocked;

    private void Start()
    {
        m_Inventory = FindFirstObjectByType<PlayerInventory>();
        m_Inventory.OnAllItemsCollected += Unlock;

        if (m_Inventory.HasAllItems)
            Unlock();
        else
            SetColor(lockedColor);
    }

    private void OnDestroy()
    {
        if (m_Inventory != null)
            m_Inventory.OnAllItemsCollected -= Unlock;
    }

    private void Unlock()
    {
        m_Unlocked = true;
        SetColor(unlockedColor);
    }

    private void SetColor(Color color)
    {
        if (doorRenderer != null)
            doorRenderer.material.color = color;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!m_Unlocked) return;
        if (other.GetComponentInParent<PlayerInventory>() == null) return;

        SceneManager.LoadScene("FinalCombat");
    }
}