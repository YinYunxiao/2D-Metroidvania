using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGoundedState : PlayerState
{
    public PlayerGoundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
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

        if (Input.GetKeyDown(KeyCode.Space))
            stateMachine.ChangeState(player.jumpState);

        if(!player.CanJump())
            stateMachine.ChangeState(player.inTheAirState);

        if(Input.GetKeyDown(KeyCode.Mouse0))
            player.mouseClickCount++;

        if (Input.GetKeyDown(KeyCode.Mouse1) && SkillManager.instance.throwSword.CanUseSkill())
            stateMachine.ChangeState(player.aimSwordState);

        if(player.mouseClickCount > 0)
        {
            if (player.comboCount == 0)
                stateMachine.ChangeState(player.attack1State);
            else if (player.comboCount == 1)
                stateMachine.ChangeState(player.attack2State);
            else if (player.comboCount == 2)
                stateMachine.ChangeState(player.attack3State);
        }
    }
}
