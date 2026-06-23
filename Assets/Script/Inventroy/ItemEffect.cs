using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Item Effect",menuName ="Item Effect")]
public class ItemEffect : ScriptableObject
{
    public virtual void ExecuteEffect(Collider2D[] _colliders,float _damage)
    {
        Debug.Log("Effect Executed");
    }

    public virtual void ExecuteEffect(float _damage,Enemy _enemy)
    {
        Debug.Log("Effect Executed");
    }

    public virtual void ExecuteEffect()
    {
        Debug.Log("Effect Executed");
    }
}
