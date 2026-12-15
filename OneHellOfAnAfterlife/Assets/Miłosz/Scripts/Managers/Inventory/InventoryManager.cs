using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public event Action<GameObject> OnItemAdded;
    public event Action<GameObject> OnItemRemoved;
    
    [ReadOnly]
    [SerializeField] private Dictionary<string,ItemType> _itemsInInventory;
    
    public static InventoryManager instance;
    
    void Awake()
    {
        instance = this;
        _itemsInInventory = new Dictionary<string,ItemType>();
    }
    
    public void AddToInventory(GameObject item)
    {
        var inventoryItemScript = item.GetComponent<InventoryItemScript>();
        
        var id  = inventoryItemScript.ID;
        var itemType = inventoryItemScript.itemType;
        
        if (_itemsInInventory.TryAdd(id, itemType))
        {
            OnItemAdded?.Invoke(item);
        }
    }

    public void RemoveFromInventory(GameObject item)
    {
        var id = item.GetComponent<InventoryItemScript>().ID;
        
        bool result = _itemsInInventory.Remove(id);
        if (result) OnItemRemoved?.Invoke(item);
    }

    //Napisać funkcję która bedzie potrzebna aby uzyskać dane.
}
