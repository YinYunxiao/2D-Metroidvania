using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftingInfo : MonoBehaviour
{
    public EquipmentData equipmentData;

    private TextMeshProUGUI equipmentNameText;
    private Button craftButton;
    private TextMeshProUGUI craftButtonText;

    private UI_HavingSlot[] havingSlots;
    private UI_ReqirementSlot[] reqirementSlots;


    private void Start()
    {
        equipmentNameText = GetComponentInChildren<TextMeshProUGUI>();
        craftButton = GetComponentInChildren<Button>();
        craftButtonText = craftButton.GetComponentInChildren<TextMeshProUGUI>();

        havingSlots = GetComponentsInChildren<UI_HavingSlot>();
        reqirementSlots = GetComponentsInChildren<UI_ReqirementSlot>();
    }

    private void Update()
    { 
        if (equipmentData != null)
        {
            craftButton.gameObject.SetActive(true);
            equipmentNameText.text = equipmentData.itemName;
            if (equipmentData.CanCraft())
            {
                craftButtonText.text = "合成";
            }
            else
            {
                craftButtonText.text = "材料不足";
            }

            List<InventoryItem> reqirementItems = equipmentData.GetInventoryItems();


            for (int i = 0; i < reqirementItems.Count; i++)
            {
                reqirementSlots[i].item = reqirementItems[i];
                if (Inventory.instance.inventroyDictionary.ContainsKey(reqirementItems[i].data))
                    havingSlots[i].item = Inventory.instance.inventroyDictionary[reqirementItems[i].data];
                else
                    havingSlots[i].item = null;
            }

            for (int i = reqirementItems.Count; i < 3; i++)
            {
                reqirementSlots[i].item = null;
                havingSlots[i].item = null;
            }

        }
        else
        {
            craftButton.gameObject.SetActive(false);
            equipmentNameText.text = "请选择装备";
        }
    }

    public void Craft()
    {
        if (equipmentData.CanCraft())
            equipmentData.Craft();
    }
}
