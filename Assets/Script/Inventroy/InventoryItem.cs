using UnityEngine;

[System.Serializable]
public class InventoryItem
{
    public ItemData data;
    public int stackSize;
    public bool isEquipped;

    public InventoryItem(ItemData _itemData)
    {
        data = _itemData;
        stackSize = 1;
    }

    public InventoryItem(ItemData _itemData, int _stackSize)
    {
        data = _itemData;
        stackSize = _stackSize;
    }

    public void AddStack() => stackSize++;
    public void AddStack(int _amount) => stackSize += _amount;
    public void RemoveStack() => stackSize--;
    public void RemoveStack(int _amount)
    {
        if (stackSize >= _amount)
            stackSize -= _amount;
        else
            Debug.Log("Not Enough Stacks To Remove");
    }
}
