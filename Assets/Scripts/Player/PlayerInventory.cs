using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private int itemsRequired = 4;

    public int ItemCount => GameState.ItemCount;
    public int ItemsRequired => itemsRequired;
    public bool HasAllItems => ItemCount >= itemsRequired;

    public event Action<int, int> OnItemCollected;
    public event Action OnAllItemsCollected;

    public void AddItem(string itemId)
    {
        if (!GameState.CollectedItemIds.Add(itemId)) return; // ya estaba recogido

        GameState.ItemCount++;
        OnItemCollected?.Invoke(ItemCount, itemsRequired);

        if (ItemCount == itemsRequired)
            OnAllItemsCollected?.Invoke();
    }
}