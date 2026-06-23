using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonHitState : SkeletonState
{
    public SkeletonHitState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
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
        if(hitAnimationCalled)
            skeleton.stateMachine.ChangeState(skeleton.idleState);

        
    }
}
