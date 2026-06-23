using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private ItemData[] probableDrops;
    public List<ItemData> drops;

    [SerializeField] private GameObject itemPrefab;

    public void GenerateDrops()
    {
        drops = new List<ItemData>();
        for(int i = 0; i < probableDrops.Length; i++)
        {
            if(Random.Range(0f, 1f) < probableDrops[i].dropChance * PlayerManager.instance.player.stats.dropChanceBonus.GetValue())
            {
                drops.Add(probableDrops[i]);
            }
        }
    }

    public void Drop()
    {
        GenerateDrops();
        for (int i = 0; i < drops.Count; i++)
        {
            GameObject newitem = Instantiate(itemPrefab, transform.position, Quaternion.identity);
            Vector2 velocity = new Vector2(Random.Range(-2, 2), Random.Range(3, 5));

            newitem.GetComponent<Item>().Setup(drops[i], velocity);
        }
    }
}
