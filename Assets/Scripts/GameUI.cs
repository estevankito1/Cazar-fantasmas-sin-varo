using System.Collections;
using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float messageDuration = 5f;

    private PlayerInventory m_Inventory;

    private void Start()
    {
        m_Inventory = FindFirstObjectByType<PlayerInventory>();

        messageText.gameObject.SetActive(false);
        UpdateCounter(m_Inventory.ItemCount, m_Inventory.ItemsRequired);

        m_Inventory.OnItemCollected += UpdateCounter;
        m_Inventory.OnAllItemsCollected += ShowFinalMessage;
    }

    private void OnDestroy()
    {
        if (m_Inventory == null) return;
        m_Inventory.OnItemCollected -= UpdateCounter;
        m_Inventory.OnAllItemsCollected -= ShowFinalMessage;
    }

    private void UpdateCounter(int current, int required)
    {
        counterText.text = $"Reliquias: {current}/{required}";
    }

    private void ShowFinalMessage()
    {
        StartCoroutine(ShowMessageRoutine());
    }

    private IEnumerator ShowMessageRoutine()
    {
        messageText.gameObject.SetActive(true);
        yield return new WaitForSeconds(messageDuration);
        messageText.gameObject.SetActive(false);
    }
}