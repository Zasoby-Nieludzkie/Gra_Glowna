using UnityEngine;

public class ItemScript : MonoBehaviour
{
    [Header("Selected item prefab")]
    [SerializeField] public GameObject itemPrefab;
    
    [Header("Selected item scriptable object")]
    [SerializeField] public ItemStats itemStats;
}
