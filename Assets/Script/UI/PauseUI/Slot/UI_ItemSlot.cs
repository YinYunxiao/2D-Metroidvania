using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler
{
    protected Image itemImage;
    protected TextMeshProUGUI itemText;
    private UI_ItemInfo itemInfo;

    public InventoryItem item;

    private void Start()
    {
        itemImage = GetComponentInChildren<Image>();
        itemText = GetComponentInChildren<TextMeshProUGUI>();
        itemInfo = Inventory.instance.itemInfo;
    }

    private void Update()
    {
        UpdateSlot();
    }

    public void UpdateSlot()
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
            itemImage.color = Color.black;
            itemText.text = "";
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (item != null)
        {
            itemInfo.item = item;
        }
    }
}
