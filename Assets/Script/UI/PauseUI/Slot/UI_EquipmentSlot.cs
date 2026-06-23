using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UI_EquipmentSlot : MonoBehaviour, IPointerDownHandler
{
    private Image itemImage;
    private UI_ItemInfo itemInfo;

    public InventoryItem item;

    private void Start()
    {
        itemImage = GetComponentInChildren<Image>();
        itemInfo = Inventory.instance.itemInfo;
    }

    private void Update()
    {
        UpdateSlot();
    }

    public void UpdateSlot()
    {
        if (item.data != null)
        {
            itemImage.sprite = item.data.icon;
            itemImage.color = Color.white;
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
            itemInfo.item = item;
        }
    }
}
