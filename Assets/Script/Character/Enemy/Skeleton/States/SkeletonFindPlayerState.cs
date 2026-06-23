using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonFindPlayerState : SkeletonGroundedState
{
    

    public SkeletonFindPlayerState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName) : base(_skeleton, _stateMachine, _animBoolName)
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

        if(skeleton.transform.position.x < skeleton.playerTransform.position.x-0.1f && skeleton.facingDirection == -1)
            skeleton.Flip();
        else if(skeleton.transform.position.x > skeleton.playerTransform.position.x+0.1f && skeleton.facingDirection == 1)
            skeleton.Flip();

        if (skeleton.IsPlayer())
            skeleton.SetVelocity(0, 0);
        else
            skeleton.SetVelocity(skeleton.runSpeed * skeleton.facingDirection, skeleton.rb.velocity.y);

        // if can't trace player
        if (skeleton.playerTransform.position.x - skeleton.transform.position.x > skeleton.tracePlayerDistance
            || skeleton.transform.position.x - skeleton.playerTransform.position.x > skeleton.tracePlayerDistance
            || skeleton.IsWall() || !skeleton.ForwardIsGround())
            skeleton.stateMachine.ChangeState(skeleton.idleState);

    }
}
