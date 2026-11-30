using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class InventoryUIScript : MonoBehaviour
{
    [SerializeField] private ItemInteractor itemInteractor;
    [SerializeField] private Transform itemSpawner;

    private RectTransform _spawnRect;
    private List<GameObject> _spawnedItems;
    private List<GameObject> _itemsToSpawn;

    private void Awake()
    {
        _spawnedItems  = new List<GameObject>();
        _itemsToSpawn = new List<GameObject>();
        _spawnRect = itemSpawner.GetComponent<RectTransform>();
        itemInteractor.OnItemEntered += AddItem;
        itemInteractor.OnItemExited += RemoveItem;
    }

    private void OnEnable()
    {
        RefreshInventory();
    }

    private void RefreshInventory()
    {

        foreach (var item in _itemsToSpawn)
        {
            
            var newItem = Instantiate(item.GetComponent<ItemScript>().itemPrefab, itemSpawner, false);
            
            _spawnedItems.Add(newItem);
            
            float x = Random.Range(-_spawnRect.rect.width / 2, _spawnRect.rect.width / 2);
            float y = Random.Range(-_spawnRect.rect.height / 2, _spawnRect.rect.height / 2);
            
            newItem.transform.localPosition = new Vector3(x, y, 0);
            
        }
        
        _itemsToSpawn.Clear();
    }

    void AddItem(GameObject item)
    {
        _itemsToSpawn.Add(item);
    }

    void RemoveItem(GameObject item)
    {
        _spawnedItems.Remove(item);
        _itemsToSpawn.Remove(item);
    }

    private void OnDestroy()
    {
        itemInteractor.OnItemEntered -= AddItem;
        itemInteractor.OnItemExited -= RemoveItem;
    }
}
