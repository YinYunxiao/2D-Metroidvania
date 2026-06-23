using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_Equipment : MonoBehaviour
{
    private Inventory inventory;

    [Header("Equipment")]
    private UI_EquipmentSlot[] equipmentSlots = new UI_EquipmentSlot[4];


    private void Start()
    {
        inventory = Inventory.instance;
        equipmentSlots = GetComponentsInChildren<UI_EquipmentSlot>();
    }

    private void Update()
    {
        if (inventory.weaponItem != null && inventory.weaponItem.data != null)
            equipmentSlots[0].item = inventory.weaponItem;
        else
            equipmentSlots[0].item.data = null;

        if (inventory.armorItem != null && inventory.armorItem.data != null)
            equipmentSlots[1].item = inventory.armorItem;
        else
            equipmentSlots[1].item.data = null;

        if (inventory.amuletItem != null && inventory.amuletItem.data != null)
            equipmentSlots[2].item = inventory.amuletItem;
        else
            equipmentSlots[2].item.data = null;

        if (inventory.flaskItem != null && inventory.flaskItem.data != null)
            equipmentSlots[3].item = inventory.flaskItem;
        else
            equipmentSlots[3].item.data = null;
    }

    public void UpdateSlots()
    {

    }
}
