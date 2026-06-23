using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "HealingOnceEffect", menuName = "Item Effect/HealingOnceEffect")]
public class HealingOnceEffect : ItemEffect
{
    [SerializeField] private float healingHP;

    public override void ExecuteEffect()
    {
        PlayerManager.instance.player.stats.damageTaken -= healingHP;
    }
}
