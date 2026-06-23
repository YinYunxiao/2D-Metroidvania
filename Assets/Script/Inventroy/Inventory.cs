using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory instance;

    public EquipmentData initWeapon;
    public InventoryItem weaponItem;
    public InventoryItem armorItem;
    public InventoryItem amuletItem;
    public InventoryItem flaskItem;

    public UI_ItemInfo itemInfo;

    public List<InventoryItem> latestInventoryItems;

    public List<InventoryItem> inventoryItems;
    public Dictionary<ItemData, InventoryItem> inventroyDictionary;

    public GameObject itemDropPrefab;

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    private void Start()
    {
        inventoryItems = new List<InventoryItem>();
        inventroyDictionary = new Dictionary<ItemData, InventoryItem>();

        itemInfo = GameObject.Find("UI/PauseUI/InventroyUI/ItemInfoUI").GetComponent<UI_ItemInfo>();

        weaponItem = null;
        armorItem = null;
        amuletItem = null;
        flaskItem = null;

        AddWeaponItem(new InventoryItem(initWeapon));
    }

    public void AddWeaponItem(InventoryItem _inventoryItem)
    {
        EquipmentData data;
        if (weaponItem != null)
        {
            if (weaponItem.data != null)
            {
                data = weaponItem.data as EquipmentData;
                data.RemoveModifiers();
            }
            this.AddItem(weaponItem.data);
        }
        this.ThrowAwayItem(_inventoryItem.data);
        weaponItem = new InventoryItem(_inventoryItem.data);
        data = weaponItem.data as EquipmentData;
        data.AddModifiers();
        weaponItem.isEquipped = true;
    }
    public void RemoveWeaponItem()
    {
        if (weaponItem.data != null)
        {
            EquipmentData data = weaponItem.data as EquipmentData;
            data.RemoveModifiers();
        }
        weaponItem.isEquipped = false;
        this.AddItem(weaponItem.data);
        weaponItem = null;

    }


    public void AddArmorItem(InventoryItem _inventoryItem)
    {
        EquipmentData data;
        if (armorItem != null)
        {
            if (armorItem.data != null)
            {
                data = armorItem.data as EquipmentData;
                data.RemoveModifiers();
            }
            this.AddItem(armorItem.data);
        }
        this.ThrowAwayItem(_inventoryItem.data);
        armorItem = new InventoryItem(_inventoryItem.data);
        data = armorItem.data as EquipmentData;
        data.AddModifiers();
        armorItem.isEquipped = true;
    }
    public void RemoveArmorItem()
    {
        if (armorItem.data != null)
        {
            EquipmentData data = armorItem.data as EquipmentData;
            data.RemoveModifiers();
        }
        armorItem.isEquipped = false;
        this.AddItem(armorItem.data);
        armorItem = null;
    }


    public void AddAmuletItem(InventoryItem _inventoryItem)
    {
        EquipmentData data;
        if (amuletItem != null)
        {
            if (amuletItem.data != null)
            {
                data = amuletItem.data as EquipmentData;
                data.RemoveModifiers();
            }
            this.AddItem(amuletItem.data);
        }
        this.ThrowAwayItem(_inventoryItem.data);
        amuletItem = new InventoryItem(_inventoryItem.data);
        data = amuletItem.data as EquipmentData;
        data.AddModifiers();
        amuletItem.isEquipped = true;
    }
    public void RemoveAmuletItem()
    {
        if (amuletItem.data != null)
        {
            EquipmentData data = amuletItem.data as EquipmentData;
            data.RemoveModifiers();
        }
        amuletItem.isEquipped = false;
        this.AddItem(amuletItem.data);
        amuletItem = null;
    }


    public void AddFlaskItem(InventoryItem _inventoryItem)
    {
        EquipmentData data;
        if (flaskItem != null)
        {
            if (flaskItem.data != null)
            {
                data = flaskItem.data as EquipmentData;
                data.RemoveModifiers();
            }
            this.AddItem(flaskItem.data);
        }
        this.ThrowAwayItem(_inventoryItem.data);
        flaskItem = new InventoryItem(_inventoryItem.data);
        data = flaskItem.data as EquipmentData;
        data.AddModifiers();
        flaskItem.isEquipped = true;
    }
    public void RemoveFlaskItem()
    {
        if (flaskItem.data != null)
        {
            EquipmentData data = flaskItem.data as EquipmentData;
            data.RemoveModifiers();
        }
        flaskItem.isEquipped = false;
        this.AddItem(flaskItem.data);
        flaskItem = null;
    }
    public void ThrowAwayFlask()
    {
        if (flaskItem.data != null)
        {
            EquipmentData data = flaskItem.data as EquipmentData;
            data.RemoveModifiers();
        }
        flaskItem = null;
    }


    public void AddItem(ItemData _itemData)
    {
        if (_itemData == null)
        {
            return;
        }
        if (inventroyDictionary.ContainsKey(_itemData))
        {
            inventroyDictionary[_itemData].AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_itemData);
            inventroyDictionary.Add(_itemData, newItem);
            inventoryItems.Add(newItem);
        }
    }

    public void AddItem(ItemData _itemData, int _amount)
    {
        if (inventroyDictionary.ContainsKey(_itemData))
        {
            inventroyDictionary[_itemData].AddStack(_amount);
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_itemData, _amount);
            inventroyDictionary.Add(_itemData, newItem);
            inventoryItems.Add(newItem);
        }
    }

    public void ThrowAwayItem(ItemData _itemData)
    {
        if (_itemData == null)
        {
            Debug.Log("RemoveItem Data is null");
            return;
        }
        if (inventroyDictionary.ContainsKey(_itemData))
        {
            inventroyDictionary[_itemData].RemoveStack();
            if (inventroyDictionary[_itemData].stackSize <= 0)
            {
                inventoryItems.Remove(inventroyDictionary[_itemData]);
                inventroyDictionary.Remove(_itemData);
            }
        }
    }

    public void RemoveItem(ItemData _itemData, int _amount)
    {
        if (inventroyDictionary.ContainsKey(_itemData))
        {
            inventroyDictionary[_itemData].RemoveStack(_amount);
            if (inventroyDictionary[_itemData].stackSize <= 0)
            {
                inventoryItems.Remove(inventroyDictionary[_itemData]);
                inventroyDictionary.Remove(_itemData);
            }
        }
    }

    public void RemoveAllItem()
    {
        if(weaponItem != null)
            AddItem(weaponItem.data);
        if(armorItem != null)
            AddItem(armorItem.data);
        if(amuletItem != null)
            AddItem(amuletItem.data);
        if(flaskItem != null)
            AddItem(flaskItem.data);
        latestInventoryItems = new List<InventoryItem>();

        foreach(InventoryItem item in inventoryItems)
        {
            latestInventoryItems.Add(item);
        }
        
        inventoryItems.Clear();
        inventroyDictionary.Clear();
        weaponItem = new InventoryItem(initWeapon);
        armorItem = null;
        amuletItem = null;
        flaskItem = null;

        foreach (InventoryItem item in latestInventoryItems)
        {
            Item drop = Instantiate(itemDropPrefab, PlayerManager.instance.player.transform.position, Quaternion.identity).GetComponent<Item>();
            drop.Setup(item.data, new Vector2(Random.Range(-2, 2), Random.Range(3, 5)));
        }
    }

    public EquipmentData GetEquipment(EquipmentType _type)
    {
        if (_type == EquipmentType.Weapon)
        {
            if (weaponItem != null)
                return weaponItem.data as EquipmentData;
            else
                return null;
        }
        else if (_type == EquipmentType.Amulet)
        {
            if (amuletItem != null)
                return amuletItem.data as EquipmentData;
            else
                return null;
        }
        else if (_type == EquipmentType.Armor)
        {
            if (armorItem != null)
                return armorItem.data as EquipmentData;
            else
                return null;
        }
        else if (_type == EquipmentType.Flask)
        {
            if (flaskItem != null)
                return flaskItem.data as EquipmentData;
            else
                return null;
        }
        else
            return null;

    }
}
