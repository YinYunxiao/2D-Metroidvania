using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.rb.gravityScale = 2;
        player.SetVelocity(player.rb.velocity.x, 0);
    }

    public override void Exit()
    {
        player.rb.gravityScale = player.gravityScale;
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(player.rb.velocity.x, player.rb.velocity.y);

        if(!player.IsWall())
            stateMachine.ChangeState(player.inTheAirState);

        if(player.IsGrounded())
            stateMachine.ChangeState(player.idleState);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.wallJumpState);
            return;
        }    
    }
}
