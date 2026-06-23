using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dash : Skill
{
    public float dashSpeed = 25;
    public int dashDirection;

    public override void UseSkill()
    {
        base.UseSkill();

        if (SkillManager.instance.clone.CanUseSkill())
            SkillManager.instance.clone.UseSkill();
    }
}
