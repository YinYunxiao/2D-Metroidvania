using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonWalkState : SkeletonGroundedState
{
    public SkeletonWalkState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        skeleton.stateTimer = Random.Range(skeleton.walkTimeMin, skeleton.walkTimeMax);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        skeleton.SetVelocity(skeleton.walkSpeed * skeleton.facingDirection, skeleton.rb.velocity.y);

        if (!skeleton.ForwardIsGround() || skeleton.IsWall())
            skeleton.Flip();

        if (skeleton.stateTimer <= 0)
            skeleton.stateMachine.ChangeState(skeleton.idleState);

    }
}
