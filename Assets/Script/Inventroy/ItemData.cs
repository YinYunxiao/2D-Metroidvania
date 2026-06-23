using UnityEngine;

public enum ItemType
{
    Material,
    Equipment
}


public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public Sprite icon;
    public string itemName;
    public float dropChance;
    public string description;
}
