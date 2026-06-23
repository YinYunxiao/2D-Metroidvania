using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    Weapon,
    Armor,
    Amulet,
    Flask
}

[CreateAssetMenu(fileName = "New Equipment Data", menuName = "Item Data/Equipment")]
public class EquipmentData : ItemData
{
    public EquipmentType equipmentType;

    [SerializeField] private List<ItemEffect> itemEffects;

    [Header("Attack Stats")]
    [SerializeField] private int attackDamage;
    [SerializeField] private int attack2Bonus;
    [SerializeField] private int attack3Bonus;

    [Header("Defensive Stats")]
    [SerializeField] private int maxHP;
    [SerializeField] private int armor;
    [SerializeField] private int magicResistance;

    [Header("Magic Stats")]
    [SerializeField] private int fireDamage;
    [SerializeField] private int iceDamage;
    [SerializeField] private int lightningDamage;

    [Header("Craft Requirement")]
    [SerializeField] private List<InventoryItem> craftRequirements;

    [Header("Heal Stats")]
    [SerializeField] private float healBonus;

    public List<InventoryItem> GetInventoryItems()
    {
        return craftRequirements;
    }

    public bool CanCraft()
    { 
        for(int i = 0; i < craftRequirements.Count; i++)
        {
            if (Inventory.instance.inventroyDictionary.ContainsKey(craftRequirements[i].data))
            {
                if (Inventory.instance.inventroyDictionary[craftRequirements[i].data].stackSize < craftRequirements[i].stackSize)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        return true;
    }

    public void Craft()
    {
        for (int i = 0; i < craftRequirements.Count; i++)
        {
            Inventory.instance.RemoveItem(craftRequirements[i].data, craftRequirements[i].stackSize);
        }
        Inventory.instance.AddItem(this);
    }

    public void AddModifiers()
    {
        PlayerStats stats = PlayerManager.instance.player.stats;

        stats.baseAttackDamage.AddEquipmentModifier(attackDamage);
        stats.attack2Bonus.AddEquipmentModifier(attack2Bonus);
        stats.attack3Bonus.AddEquipmentModifier(attack3Bonus);

        stats.maxHP.AddEquipmentModifier(maxHP);
        stats.armor.AddEquipmentModifier(armor);

        stats.fireDamage.AddEquipmentModifier(fireDamage);
        stats.iceDamage.AddEquipmentModifier(iceDamage);
        stats.lightningDamage.AddEquipmentModifier(lightningDamage);

        stats.healBonus.AddEquipmentModifier(healBonus);
    }

    public void RemoveModifiers()
    {
        PlayerStats stats = PlayerManager.instance.player.stats;

        stats.baseAttackDamage.RemoveEquipmentModifier(attackDamage);
        stats.attack2Bonus.RemoveEquipmentModifier(attack2Bonus);
        stats.attack3Bonus.RemoveEquipmentModifier(attack3Bonus);

        stats.maxHP.RemoveEquipmentModifier(maxHP);
        stats.armor.RemoveEquipmentModifier(armor);

        stats.fireDamage.RemoveEquipmentModifier(fireDamage);
        stats.iceDamage.RemoveEquipmentModifier(iceDamage);
        stats.lightningDamage.RemoveEquipmentModifier(lightningDamage);

        stats.healBonus.RemoveEquipmentModifier(healBonus);
    }

    public void ExecuteEffects(Collider2D[] _colliders , float _damage)
    {
        foreach (ItemEffect itemEffect in itemEffects)
        {
            itemEffect.ExecuteEffect(_colliders, _damage);
        }
    }

    public void ExecuteEffects(float _damage,Enemy _enemy)
    {
        foreach (ItemEffect itemEffect in itemEffects)
        {
            itemEffect.ExecuteEffect(_damage, _enemy);
        }
    }

    public void ExecuteEffects()
    {
        foreach (ItemEffect itemEffect in itemEffects)
        {
            itemEffect.ExecuteEffect();
        }
    }
}
