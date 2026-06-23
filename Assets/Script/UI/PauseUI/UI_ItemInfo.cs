using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ItemInfo : MonoBehaviour
{
    public InventoryItem item;

    [SerializeField] private TextMeshProUGUI itemName;

    private Button[] button = new Button[2];
    private TextMeshProUGUI[] buttonText = new TextMeshProUGUI[2];

    private void Start()
    {
        itemName = GetComponentInChildren<TextMeshProUGUI>();
        button = GetComponentsInChildren<Button>();
        for (int i = 0; i < button.Length; i++)
        {
            buttonText[i] = button[i].GetComponentInChildren<TextMeshProUGUI>();
        }

    }

    private void Update()
    {
        UpdateItemMenu();
    }

    private void UpdateItemMenu()
    {
        if (item.data != null && item.stackSize > 0)
        {
            for (int i = 0; i < button.Length; i++)
            {
                button[i].gameObject.SetActive(true);
            }

            itemName.text = item.data.itemName;
            if (item.data.itemType == ItemType.Material)
            {
                buttonText[0].text = "打开合成页面";
                buttonText[1].text = "丢弃";
            }
            else if (item.data.itemType == ItemType.Equipment)
            {
                if (!item.isEquipped)
                {
                    buttonText[0].text = "装备";
                    buttonText[1].text = "丢弃";
                }
                else
                {
                    button[0].gameObject.SetActive(false);
                    buttonText[1].text = "卸下";
                }
            }
        }
        else
        {
            itemName.text = "请选择物品";
            for (int i = 0; i < button.Length; i++)
            {
                button[i].gameObject.SetActive(false);
            }
        }
    }
}
