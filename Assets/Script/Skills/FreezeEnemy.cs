using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FreezeEnemy : Skill
{
    public override void UseSkill()
    {
        base.UseSkill();
        Collider2D[] colliders = Physics2D.OverlapCircleAll(PlayerManager.instance.player.transform.position, 10f);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].GetComponent<Enemy>() != null)
            {
                colliders[i].GetComponent<Enemy>().Freeze();
            }
        }
    }
}
