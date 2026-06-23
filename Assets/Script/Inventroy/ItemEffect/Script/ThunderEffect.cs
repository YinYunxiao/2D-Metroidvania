using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="ThunderEffect",menuName = "Item Effect/ThunderEffect")]
public class ThunderEffect : ItemEffect
{
    [SerializeField] private GameObject thunderPrefab;

    public override void ExecuteEffect(Collider2D[] _colliders, float _damage)
    {
        foreach (Collider2D collider in _colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
            {
                Instantiate(thunderPrefab,
                    collider.GetComponent<Enemy>().transform.position,
                    Quaternion.identity);
                break;
            }
        }
    }
}
