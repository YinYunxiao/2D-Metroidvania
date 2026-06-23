using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordFlyBackState : SwordState
{
    private Vector2 startPosition;
    private Vector2 endPosition;
    private Vector2 velocity;

    public SwordFlyBackState(Sword _sword, SwordStateMachine _stateMachine, string _animBoolName) : base(_sword, _stateMachine, _animBoolName)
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
        startPosition = sword.transform.position;
        endPosition = PlayerManager.instance.player.transform.position;
        velocity = (endPosition - startPosition).normalized * SkillManager.instance.throwSword.comeBackSpeed;
        sword.SetVelocity(velocity.x, velocity.y);
        if (Mathf.Abs(startPosition.x - endPosition.x) < 0.1 && Mathf.Abs(startPosition.y - endPosition.y) < 0.1)
            SkillManager.instance.throwSword.DestroySword();
    }
}
