using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class UI_ItemInfoBE : MonoBehaviour
{
    private UI_ItemInfo itemInfo;

    private UI_PauseUIManager pauseUIManager;

    private void Start()
    {
        itemInfo = GetComponentInParent<UI_ItemInfo>();
        pauseUIManager = GameObject.Find("UI/PauseUI").GetComponent<UI_PauseUIManager>();
    }

    public void OnClickButton1()
    {
        if (itemInfo.item.data.itemType == ItemType.Material)
        {
            pauseUIManager.OpenCrafting();
        }
        else if (itemInfo.item.data.itemType == ItemType.Equipment)
        {
            EquipmentData data = (EquipmentData)itemInfo.item.data;

            if (data.equipmentType == EquipmentType.Weapon)
                Inventory.instance.AddWeaponItem(itemInfo.item);
            else if (data.equipmentType == EquipmentType.Armor)
                Inventory.instance.AddArmorItem(itemInfo.item);
            else if (data.equipmentType == EquipmentType.Amulet)
                Inventory.instance.AddAmuletItem(itemInfo.item);
            else if (data.equipmentType == EquipmentType.Flask)
                Inventory.instance.AddFlaskItem(itemInfo.item);
        }
    }

    public void OnClickButton2()
    {
        if (itemInfo.item.isEquipped)
        {
            EquipmentData data = (EquipmentData)itemInfo.item.data;

            if (data.equipmentType == EquipmentType.Weapon)
                Inventory.instance.RemoveWeaponItem();
            else if (data.equipmentType == EquipmentType.Armor)
                Inventory.instance.RemoveArmorItem();
            else if (data.equipmentType == EquipmentType.Amulet)
                Inventory.instance.RemoveAmuletItem();
            else if (data.equipmentType == EquipmentType.Flask)
                Inventory.instance.RemoveFlaskItem();

            itemInfo.item = new InventoryItem(data);
        }
        else
            Inventory.instance.ThrowAwayItem(itemInfo.item.data);
    }
}
