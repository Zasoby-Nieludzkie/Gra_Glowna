using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [ReadOnly]
    [SerializeField] public List<GameObject> itemsInInventory;
    
    public static InventoryManager instance;
    
    void Awake()
    {
        instance = this;
        itemsInInventory = new List<GameObject>();
    }
}
