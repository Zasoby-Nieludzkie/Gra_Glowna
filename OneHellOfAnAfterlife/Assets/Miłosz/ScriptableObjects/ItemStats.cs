using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemStats", menuName = "Scriptable Objects/ItemStats")]
public class ItemStats : ScriptableObject
{
    public Sprite[] sprites;
    public ItemType itemType;
    public string description;
    
    [Header("Size")]
    public int height;
    public int width;
    
    [Header("Shape")]
    public List<bool> dimensions;
}

public enum ItemType
{
    None = 0,
    Cube = 1,
    Sphere = 2,
    Cylinder = 3,
}
