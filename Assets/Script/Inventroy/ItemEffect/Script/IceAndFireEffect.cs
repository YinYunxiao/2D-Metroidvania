using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IceAndFireEffect", menuName = "Item Effect/IceAndFireEffect")]
public class IceAndFireEffect : ItemEffect
{
    [SerializeField] private GameObject iceAndFirePrefab; 

    public override void ExecuteEffect(Collider2D[] _colliders, float _damage)
    {
        if (PlayerManager.instance.player.comboCount >= 2)
        {
            Instantiate(iceAndFirePrefab, PlayerManager.instance.player.attackCheck.position, Quaternion.identity);
        }
    }
}
