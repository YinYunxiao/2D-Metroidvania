using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTrigger : MonoBehaviour
{
    private Item item;

    private void Start()
    {
        item = GetComponentInParent<Item>();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            if (!collision.GetComponent<Player>().dead)
                item.PickUp();
        }
    }
}
