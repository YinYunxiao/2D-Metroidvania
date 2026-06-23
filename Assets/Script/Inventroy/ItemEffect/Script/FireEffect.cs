using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FireEffect", menuName = "Item Effect/FireEffect")]
public class FireEffect : ItemEffect
{
    public override void ExecuteEffect(Collider2D[] _colliders,float _damage)
    {
        foreach (Collider2D collider in _colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
            {
                collider.GetComponent<Enemy>().Fired();
            }
        }
    }
}
