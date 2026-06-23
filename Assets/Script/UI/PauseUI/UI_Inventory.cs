using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_Inventory : MonoBehaviour
{
    private Inventory inventory;
    private GameObject scrollViewContent;
    private RectTransform scrollRect;

    [Header("Inventroy UI")]
    private List<UI_ItemSlot> itemSlots;
    [SerializeField] private GameObject itemSlotPrefab;

    private void Start()
    {
        inventory = Inventory.instance;
        scrollViewContent = GetComponent<ScrollRect>().content.gameObject;
        scrollRect = scrollViewContent.GetComponent<RectTransform>();
        itemSlots = new List<UI_ItemSlot>();
        for (int i = 0; i < inventory.inventoryItems.Count; i++)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, scrollViewContent.transform);
            itemSlots.Add(newSlot.GetComponent<UI_ItemSlot>());
        }
    }

    private void Update()
    {
        while(inventory.inventoryItems.Count > itemSlots.Count)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, scrollViewContent.transform);
            itemSlots.Add(newSlot.GetComponent<UI_ItemSlot>());
        }

        while(inventory.inventoryItems.Count < itemSlots.Count)
        {
            Destroy(itemSlots[itemSlots.Count - 1].gameObject);
            itemSlots.RemoveAt(itemSlots.Count - 1);
        }

        for (int i = 0; i < inventory.inventoryItems.Count; i++)
        {
            if (inventory.inventoryItems[i] != null)
            {
                itemSlots[i].item = inventory.inventoryItems[i];
            }
        }
        for (int i = inventory.inventoryItems.Count; i < itemSlots.Count; i++)
            itemSlots[i].item = null;

        scrollRect.sizeDelta = new Vector2(scrollRect.sizeDelta.x, inventory.inventoryItems.Count / 5 * 130);
    }
}
