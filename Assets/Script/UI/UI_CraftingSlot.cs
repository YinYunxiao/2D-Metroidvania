using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_CraftingSlot : MonoBehaviour, IPointerDownHandler
{
    [SerializeField]private Image itemImage;
    private UI_CraftingInfo craftingInfo;

    public InventoryItem item;

    private void Start()
    {
        itemImage = GetComponentInChildren<Image>();
        craftingInfo = transform.parent.parent.GetComponentInChildren<UI_CraftingInfo>();
    }

    private void Update()
    {
        UpdateSlot();
    }

    public void UpdateSlot()
    {
        if (item.data != null)
        {
            EquipmentData data = item.data as EquipmentData;

            itemImage.sprite = item.data.icon;

            if (data.CanCraft())
                itemImage.color = Color.white;
            else
                itemImage.color = Color.gray;
            
        }
        else
        {
            itemImage.sprite = null;
            itemImage.color = Color.black;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (item.data != null)
        {
            craftingInfo.equipmentData = item.data as EquipmentData;
        }
    }
}
