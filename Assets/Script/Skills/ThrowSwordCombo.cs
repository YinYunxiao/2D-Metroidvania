using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowSwordCombo : Skill
{
    public float comboRadius = 10;
    public int comboCount = 0;
    public float secondPerAttack = 1;
    public float comboBonus = 1.5f;

    private void Start()
    {
        damage = PlayerManager.instance.player.stats.baseAttackDamage.GetValue();
    }

    protected override void Update()
    { 
        base.Update();
        if(durationTimer <= 0)
            comboCount = 0;
    }
}
