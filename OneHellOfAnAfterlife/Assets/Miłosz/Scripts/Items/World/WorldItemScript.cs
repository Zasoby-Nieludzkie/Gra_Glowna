using System;
using UnityEngine;

public class WorldItemScript : MonoBehaviour
{
    [Header("Selected item prefab")]
    [SerializeField] public GameObject itemPrefab;
    
    [Header("Selected item scriptable object")]
    [SerializeField] public ItemStats itemStats;
    
    private string _id;

    public string ID => _id;

    private void Awake()
    {
        _id = Guid.NewGuid().ToString();
    }
}
