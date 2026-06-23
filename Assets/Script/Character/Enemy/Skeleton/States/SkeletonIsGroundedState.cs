using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGroundedState : SkeletonState
{
    public SkeletonGroundedState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (skeleton.CanFindPlayer() && !skeleton.IsWall() && skeleton.ForwardIsGround() && skeleton.attackCooldownTimer <= 0)
            skeleton.stateMachine.ChangeState(skeleton.findPlayerState);

        if (skeleton.IsPlayer() && skeleton.attackCooldownTimer <= 0)
            skeleton.stateMachine.ChangeState(skeleton.attackState);

        if (skeleton.IsPlayer() && skeleton.attackCooldownTimer > 0)
            skeleton.stateMachine.ChangeState(skeleton.idleState);

        
    }
}
