using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyStats : MonoBehaviour
{
    public int level = 1;
    [Range(0,1)]
    [SerializeField] private float percentage = 0.1f;

    public Stats maxHP;
    public float damageTaken;
    public float currentHP;
    public Stats baseAttackDamage;
    public float currentAttackDamage;

    protected Slider healthBar;

    public int XPBonus = 20;

    protected virtual void Start()
    {
        healthBar = GetComponentInChildren<Slider>();
        level = PlayerManager.instance.player.GetComponent<PlayerStats>().level;
        Modifier();
        currentHP = maxHP.GetValue();
    }

    protected virtual void Update()
    {
        currentAttackDamage = baseAttackDamage.GetValue();
        currentHP = maxHP.GetValue() - damageTaken;
        healthBar.value = currentHP / maxHP.GetValue();
    }

    private void Modifier()
    {
        for(int i = 1; i < level; i++)
        {
            maxHP.AddEquipmentModifier(maxHP.GetValue() * percentage);
            baseAttackDamage.AddEquipmentModifier(baseAttackDamage.GetValue() * percentage);
            XPBonus += (int)(XPBonus * percentage);
        }
    }
}
