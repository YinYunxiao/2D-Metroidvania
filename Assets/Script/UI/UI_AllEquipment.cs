using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_AllEquipment : MonoBehaviour
{
    private EquipmentsList equipmentsList;
    [SerializeField] private GameObject slotPrefab;
    private UI_CraftingSlot[] slots;

    private void Start()
    {
        equipmentsList = EquipmentsList.intance;

        for (int i = 0; i < equipmentsList.equipments.Count; i++)
        {

            Instantiate(slotPrefab, this.transform);
        }

        slots = GetComponentsInChildren<UI_CraftingSlot>();
    }

    private void Update()
    {
        for (int i = 0; i < equipmentsList.equipments.Count; i++)
            slots[i].item.data = equipmentsList.equipments[i];
    }
}
