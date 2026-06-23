using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerState
{
    public PlayerAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.stateTimer = 0.1f;
    }

    public override void Exit()
    {
        player.mouseClickCount--;
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        //使Player有一定惯性
        if (player.stateTimer <= 0)
            player.SetVelocity(0, 0);

        if (attackOverTriggerCalled)
            stateMachine.ChangeState(player.idleState);

        if (Input.GetKeyDown(KeyCode.Mouse0))
            player.mouseClickCount++;
    }
}
