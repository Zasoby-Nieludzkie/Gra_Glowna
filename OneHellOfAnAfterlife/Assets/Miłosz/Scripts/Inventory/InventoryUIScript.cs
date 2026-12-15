using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class InventoryUIScript : MonoBehaviour
{
    [SerializeField] private ItemInteractor itemInteractor;
    [SerializeField] private Transform itemSpawner;
    [SerializeField] private ItemsContainerScript itemContainer;

    private RectTransform _spawnRect;
    private Dictionary<string,GameObject> _spawnedItems;
    private List<GameObject> _itemsToSpawn;
    private List<GameObject> _itemsToRemove;

    private void Awake()
    {
        _spawnedItems  = new Dictionary<string,GameObject>();
        _itemsToSpawn = new List<GameObject>();
        _itemsToRemove = new List<GameObject>();
        _spawnRect = itemSpawner.GetComponent<RectTransform>();
        itemInteractor.OnItemEntered += AddItem;
        itemInteractor.OnItemExited += RemoveItem;
        InventoryManager.instance.OnItemAdded += RemoveItemAddedToInventory;
        InventoryManager.instance.OnItemRemoved += AddItemRemovedFromInventory;
    }

    private void OnEnable()
    {
        RefreshInventory();
    }

    private void RefreshInventory()
    {
        foreach (var item in _itemsToRemove)
        {
            if (!_itemsToSpawn.Contains(item))
            {
                if (_spawnedItems.Remove(item.GetComponent<WorldItemScript>().ID, out GameObject spawnedItem))
                {
                    Destroy(spawnedItem);
                }
            }
        }
        
        _itemsToRemove.Clear();

        foreach (var item in _itemsToSpawn)
        {
            var worldItemScript = item.GetComponent<WorldItemScript>();
            
            if(_spawnedItems.ContainsKey(worldItemScript.ID)) continue;
            
            var newItem = Instantiate(worldItemScript.itemPrefab, itemSpawner, false);


            var inventoryItemScript = newItem.GetComponent<InventoryItemScript>();
            
            inventoryItemScript.ID = worldItemScript.ID;
            inventoryItemScript.itemType = worldItemScript.itemStats.itemType;
            
            _spawnedItems.Add(worldItemScript.ID, newItem);
            
            float x = Random.Range(-_spawnRect.rect.width / 2, _spawnRect.rect.width / 2);
            float y = Random.Range(-_spawnRect.rect.height / 2, _spawnRect.rect.height / 2);
            
            newItem.transform.localPosition = new Vector3(x, y, 0);
            
        }
        
        _itemsToSpawn.Clear();
    }

    private void AddItem(GameObject item)
    {
        _itemsToSpawn.Add(item);
    }

    private void RemoveItem(GameObject item)
    {
        
        if (!_itemsToRemove.Contains(item))
        {
            _itemsToRemove.Add(item);
        }
        
        _itemsToSpawn.Remove(item);
    }

    private void AddItemRemovedFromInventory(GameObject item)
    {
        var id = item.GetComponent<InventoryItemScript>().ID;
        
        itemContainer.ShowItem(id);
    }

    private void RemoveItemAddedToInventory(GameObject item)
    {
        var id = item.GetComponent<InventoryItemScript>().ID;
        
        itemContainer.HideItem(id);
    }

    private void OnDestroy()
    {
        itemInteractor.OnItemEntered -= AddItem;
        itemInteractor.OnItemExited -= RemoveItem;
        InventoryManager.instance.OnItemAdded -= AddItem;
        InventoryManager.instance.OnItemRemoved -= RemoveItem;
    }
}
