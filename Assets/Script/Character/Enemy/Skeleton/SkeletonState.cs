using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonState : EnemyState
{
    public Skeleton skeleton { get; private set;}
    

    protected bool attackOverTriggerCalled = false;
    public bool hitAnimationCalled = false;

    public SkeletonState(Skeleton _skeleton, SkeletonStateMachine _stateMachine, string _animBoolName):base(_skeleton, _stateMachine, _animBoolName)
    {
        skeleton = _skeleton;
    }

    public override void Enter()
    {
        skeleton.animator.SetBool(animBoolName, true);
        attackOverTriggerCalled = false;
        hitAnimationCalled = false;
    }

    public override void Exit()
    {
        skeleton.animator.SetBool(animBoolName, false);
    }

    public override void Update()
    {
        skeleton.stateTimer -= Time.deltaTime;
        skeleton.attackCooldownTimer -= Time.deltaTime;

    }

    public void AttackOverTrigger()
    {
        attackOverTriggerCalled = true;
    }

    public void HitOverTrigger()
    {
        hitAnimationCalled = true;
    }

    public override void Freeze()
    {
        skeleton.stateMachine.ChangeState(skeleton.freezeState);
    }
}
