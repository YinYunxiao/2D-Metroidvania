using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="HealingEffect",menuName ="Item Effect/HealingEffect")]
public class HealingEffect : ItemEffect
{
    public override void ExecuteEffect(Collider2D[] _colliders, float _damage)
    {
        foreach(Collider2D collider in _colliders)
        {
            if(collider.GetComponent<Enemy>() != null)
            {
                PlayerManager.instance.player.stats.IncreaseHP(PlayerManager.instance.player.stats.healBonus.GetValue() * _damage);
            }
        }
    }
}
