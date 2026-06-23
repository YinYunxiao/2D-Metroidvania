using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTrigger : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();

    private void AttackOverTrigger()
    {
        player.AttackOverTrigger();
    }

    private void Attack1()
    {
        player.AttackedEnemy1();
    }

    private void Attack2()
    {
        player.AttackedEnemy2();
    }

    private void Attack3()
    {
        player.AttackedEnemy3();
    }
}
