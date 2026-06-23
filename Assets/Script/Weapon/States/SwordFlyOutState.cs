using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class SwordFlyOutState : SwordState
{
    private int currentPathIndex;
    private float throwSpeed = 15f;

    private Vector2[] path => SkillManager.instance.throwSword.path;

    public SwordFlyOutState(Sword _sword, SwordStateMachine _stateMachine, string _animBoolName) : base(_sword, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        currentPathIndex = 1;
        throwSpeed= SkillManager.instance.throwSword.throwSpeed;
        sword.transform.position = path[0];
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(sword.IsGrounded())
            stateMachine.ChangeState(sword.flyInState);

        FollowPath();
        CheckHit();
    }

    private void FollowPath()
    {
        if (path == null || path.Length == 0 || currentPathIndex >= path.Length)
        {
            stateMachine.ChangeState(sword.flyInState);
            return;
        }

        Vector2 currentPos = sword.transform.position;
        Vector2 targetPos = path[currentPathIndex];

        sword.transform.position = Vector2.MoveTowards(
            currentPos,
            targetPos,
            throwSpeed * Time.deltaTime);

        // 到达检查（使用Vector2.Distance）
        if (Vector2.Distance(currentPos, targetPos) < 0.05f)
        {
            currentPathIndex++;
        }
    }

    private void CheckHit()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapCircleAll(sword.transform.position, sword.checkRadius);
        for(int i = 0; i < collider2Ds.Length; i++)
        {
            if(collider2Ds[i].GetComponent<Enemy>() != null)
            {
                collider2Ds[i].GetComponent<Enemy>().DamageWithAin(SkillManager.instance.throwSword.damage,0);
                if (SkillManager.instance.throwSwordCombo.CanUseSkill())
                {
                    SkillManager.instance.throwSwordCombo.UseSkill();
                    stateMachine.ChangeState(sword.flyToNextState);
                }
                else
                    stateMachine.ChangeState(sword.flyInState);
            }
        }
    }
}
