using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonIdleState : SkeletonGroundedState
{
    public SkeletonIdleState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        skeleton.SetVelocity(0, skeleton.rb.velocity.y);
        skeleton.stateTimer = Random.Range(skeleton.idleTimeMin, skeleton.idleTimeMax);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(skeleton.stateTimer <= 0)
            skeleton.stateMachine.ChangeState(skeleton.walkState);

        
    }
}
