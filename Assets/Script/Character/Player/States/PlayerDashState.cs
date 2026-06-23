using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.rb.gravityScale = 0;

        if (Input.GetAxisRaw("Horizontal") > 0)
            SkillManager.instance.dash.dashDirection = 1;
        else if (Input.GetAxisRaw("Horizontal") < 0)
            SkillManager.instance.dash.dashDirection = -1;
    }

    public override void Exit()
    {
        player.rb.gravityScale = player.gravityScale;
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(Input.GetAxisRaw("Horizontal") != 0)
            player.SetVelocity(SkillManager.instance.dash.dashDirection * SkillManager.instance.dash.dashSpeed, 0);
        else
            player.SetVelocity(player.facingDirection * SkillManager.instance.dash.dashSpeed, 0);

        if(SkillManager.instance.dash.durationTimer <= 0)
            stateMachine.ChangeState(player.inTheAirState); 

        if(player.IsWall()&& !player.IsGrounded())
            stateMachine.ChangeState(player.wallSlideState);
    }
}
