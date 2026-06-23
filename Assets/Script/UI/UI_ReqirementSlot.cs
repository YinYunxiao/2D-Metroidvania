using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ReqirementSlot : MonoBehaviour
{
    protected Image itemImage;
    protected TextMeshProUGUI itemText;

    public InventoryItem item;

    private void Start()
    {
        itemImage = GetComponentInChildren<Image>();
        itemText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        UpdateSlot();
    }

    private void UpdateSlot()
    {
        if (item != null && item.stackSize >= 1)
        {
            itemImage.sprite = item.data.icon;
            itemImage.color = Color.white;
            itemText.text = item.stackSize.ToString();
        }
        else
        {
            itemImage.sprite = null;
            itemImage.color = new Color(0,0,0,0);
            itemText.text = "";
        }
    }
}
