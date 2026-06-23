using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SlowDownEffect", menuName = "Item Effect/SlowDownEffect")]
public class SlowDownEffect : ItemEffect
{
    public override void ExecuteEffect(Collider2D[] _colliders,float _damage)
    {
        foreach (Collider2D collider in _colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
            {
                collider.GetComponent<Enemy>().StartCoroutine("SlowDown");
                collider.GetComponent<Enemy>().DamageWithNoAin(PlayerManager.instance.player.stats.iceDamage.GetValue(),5,1);
            }
        }
    }
}
