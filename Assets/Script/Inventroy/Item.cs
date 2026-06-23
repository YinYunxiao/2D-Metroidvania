using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private ItemData itemData;
    private SpriteRenderer spriteRenderer;

    private void OnValidate()
    {
        if (itemData == null)
            return;

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemData.icon;
        gameObject.name = "Item - " + itemData.itemName;
    }

    public void Setup(ItemData _itemData, Vector2 _velocity)
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        itemData = _itemData;
        spriteRenderer.sprite = itemData.icon;
        gameObject.name = itemData.itemName;
        rb.velocity = _velocity;
    }

    private void Update()
    {
        if(Physics2D.Raycast(transform.position, Vector2.down, 0.6f, groundLayer))
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void PickUp()
    {
        Inventory.instance.AddItem(itemData);
        Destroy(gameObject);
    }
}
