using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAttackState : SkeletonState
{
    public SkeletonAttackState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        skeleton.SetVelocity(0, 0);
        attackOverTriggerCalled= false;
    }

    public override void Exit()
    {
        base.Exit();
        skeleton.attackCooldownTimer = skeleton.attackCooldown;
    }

    public override void Update()
    {
        base.Update();
        skeleton.SetVelocity(0, 0);

        if (attackOverTriggerCalled)
            skeleton.stateMachine.ChangeState(skeleton.findPlayerState);

    }
}
