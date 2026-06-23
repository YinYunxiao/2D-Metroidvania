using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New DamageReflectionEffect", menuName = "Item Effect/DamageReflectionEffect")]
public class DamageReflectionEffect : ItemEffect
{
    [SerializeField] private float reflectionPercentage;

    public override void ExecuteEffect(float _damage,Enemy _enemy)
    {
        _enemy.DamageWithNoAin(_damage * reflectionPercentage);
    }
}
