using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack2State : PlayerAttackState
{
    public PlayerAttack2State(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        player.comboCount++;
        player.comboTimer = player.comboTime;
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }
}
