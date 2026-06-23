using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonFreezeState : SkeletonState
{
    float timer;
    private SpriteRenderer spriteRenderer => skeleton.GetComponentInChildren<SpriteRenderer>();

    public SkeletonFreezeState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        spriteRenderer.color = Color.blue;
        timer = 1f;
    }

    public override void Exit()
    {
        base.Exit();
        spriteRenderer.color = Color.white;
    }

    public override void Update()
    {
        base.Update();
        skeleton.SetVelocity(0, skeleton.rb.velocity.y);
        if(SkillManager.instance.freezeEnemy.durationTimer <= 0)
        {
            skeleton.stateMachine.ChangeState(skeleton.walkState);
        }
        if (timer <= 0)
        {
            skeleton.DamageWithNoAin(PlayerManager.instance.player.GetComponent<PlayerStats>().iceDamage.GetValue());
            skeleton.enemyFX.StartCoroutine("FreezeFX");
            timer = 1f;
        }

        timer -= Time.deltaTime;
    }
}
