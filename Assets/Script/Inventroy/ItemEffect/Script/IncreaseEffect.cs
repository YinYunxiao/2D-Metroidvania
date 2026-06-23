using System.Collections;
using System.Collections.Generic;
using UnityEditor.Playables;
using UnityEngine;
using static Cinemachine.DocumentationSortingAttribute;

enum StatsType
{
    Strength,
    Agility,
    Vitality,
    MaxHP,
    Armor,
    FireDamage,
    IceDamage,
    LightningDamage,
    DropChanceBonus,
    HealBonus,
    Attack2Bonus,
    Attack3Bonus,
}

[CreateAssetMenu(fileName ="IncreaseEffect",menuName ="Item Effect/IncreaseEffect")]
public class IncreaseEffect : ItemEffect
{
    [SerializeField] private StatsType increaseType;
    [SerializeField] private float increaseValue;
    [SerializeField] private float increaseDuration;

    public override void ExecuteEffect()
    { 
        PlayerManager.instance.player.stats.IncreaseModifier(increaseValue, increaseDuration, StatsTypeToStats(increaseType));
    }

    private Stats StatsTypeToStats(StatsType _type)
    {
        switch (_type)
        {
            case StatsType.MaxHP:
                return PlayerManager.instance.player.stats.maxHP;
            case StatsType.Armor:
                return PlayerManager.instance.player.stats.armor;
            case StatsType.FireDamage:
                return PlayerManager.instance.player.stats.fireDamage;
            case StatsType.IceDamage:
                return PlayerManager.instance.player.stats.iceDamage;
            case StatsType.LightningDamage:
                return PlayerManager.instance.player.stats.lightningDamage;
            case StatsType.DropChanceBonus:
                return PlayerManager.instance.player.stats.dropChanceBonus;
            case StatsType.HealBonus:
                return PlayerManager.instance.player.stats.healBonus;
            case StatsType.Attack2Bonus:
                return PlayerManager.instance.player.stats.attack2Bonus;
            case StatsType.Attack3Bonus:
                return PlayerManager.instance.player.stats.attack3Bonus;
        }
        Debug.Log("StatsType Not Chose");
        return null;
    }
}
