using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Main Stats")]
    public int strength; // 增加1点=*1.1倍普通攻击伤害
    public int newStrength;
    public int agility; // 增加1点=*1.1倍元素攻击伤害
    public int newAgility;
    public int vitality; // 增加1点=*1.1倍生命值
    public int newVitality;

    public int pointsCanUse;

    [Header("Defensive Stats")]
    public Stats maxHP;
    public float damageTaken;
    public float currentHP;
    public Stats armor;

    [Header("Magic Stats")]
    public Stats fireDamage;
    public Stats iceDamage;
    public Stats lightningDamage;

    [Header("Level Stats")]
    public int XP = 0;
    public int level = 1;

    [Header("Attack Stats")]
    public Stats baseAttackDamage;
    public float currentAttackDamage;
    public Stats attack2Bonus;
    public Stats attack3Bonus;

    [Header("Drop Stats")]
    public Stats dropChanceBonus;

    [Header("Heal Stats")]
    public Stats healBonus;


    private void Start()
    {
        currentHP = maxHP.GetValue();
    }

    private void Update()
    {
        currentHP = maxHP.GetValue() - damageTaken;
        currentAttackDamage = baseAttackDamage.GetValue();
    }

    public void AddXP(int _xp)
    {
        XP += _xp;
        while (XP >= level * 50)
        {
            XP -= level * 50;
            level++;
            pointsCanUse++;
        }
    }

    public void IncreaseHP(float _hp)
    {
        damageTaken -= _hp;
        if (damageTaken <= 0)
            damageTaken = 0;
        else if (damageTaken > maxHP.GetValue())
            damageTaken = maxHP.GetValue();
    }

    public void IncreaseModifier(float _modifier, float _duration, Stats _stat)
    {
        StartCoroutine(Modifier(_modifier, _duration, _stat));
    }
    private IEnumerator Modifier(float _modifier, float _duration, Stats _stat)
    { 
        _stat.AddEquipmentModifier(_modifier);
        yield return new WaitForSeconds(_duration);
        _stat.RemoveEquipmentModifier(_modifier);
    }


    public void StrengthPlus()
    {
        if(pointsCanUse > 0)
        {
            newStrength++;
            pointsCanUse--;
        }

        SetModifiers();
    }
    public void AgilityPlus()
    {
        if(pointsCanUse > 0)
        {
            newAgility++;
            pointsCanUse--;
        }
        
        SetModifiers();
    }
    public void VitalityPlus()
    {
        if(pointsCanUse > 0)
        {
            newVitality++;
            pointsCanUse--;
        }

        SetModifiers();
    }
    public void PointsReset()
    {
        pointsCanUse = newStrength + newAgility + newVitality;
        newStrength = 0;
        newAgility = 0;
        newVitality = 0;

        SetModifiers();
    }
    public void SetModifiers()
    {
        for (; strength < newStrength; strength++)
        {
            baseAttackDamage.AddBaseModifier(1.1f);
        }
        for (; strength > newStrength; strength--)
        {
            baseAttackDamage.RemoveBaseModifier(1.1f);
        }

        for (; agility < newAgility; agility++)
        {
            fireDamage.AddBaseModifier(1.1f);
            iceDamage.AddBaseModifier(1.1f);
            lightningDamage.AddBaseModifier(1.1f);
        }
        for (; agility > newAgility; agility--)
        {
            fireDamage.RemoveBaseModifier(1.1f);
            iceDamage.RemoveBaseModifier(1.1f);
            lightningDamage.RemoveBaseModifier(1.1f);
        }

        for (; vitality < newVitality; vitality++)
        {
            maxHP.AddBaseModifier(1.1f);
        }
        for (; vitality > newVitality; vitality--)
        {
            maxHP.RemoveBaseModifier(1.1f);
        }
    }
}
