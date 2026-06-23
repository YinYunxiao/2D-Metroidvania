using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;

    protected bool attackOverTriggerCalled;

    private string animBoolName;
    protected float xInput = 0;
    

    public PlayerState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName)
    {
        player = _player;
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        player.animator.SetBool(animBoolName, true);
        attackOverTriggerCalled = false;
    }

    public virtual void Exit()
    {
        player.animator.SetBool(animBoolName, false);
    }

    public virtual void Update()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        player.stateTimer -= Time.deltaTime;
        if (player.stateTimer <= 0)
            player.SetVelocity(xInput * player.moveSpeed, player.rb.velocity.y);

        player.animator.SetFloat("yVelocity", player.rb.velocity.y / player.jumpForce);

        //Dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())
        {
            SkillManager.instance.dash.UseSkill();
            stateMachine.ChangeState(player.dashState);
        }

        //AttackCombo
        player.comboTimer -= Time.deltaTime;
        if (player.comboTimer <= 0)
            player.comboCount = 0;

        //FreezeEnemy
        if(Input.GetKeyDown(KeyCode.W)&&SkillManager.instance.freezeEnemy.CanUseSkill())
            SkillManager.instance.freezeEnemy.UseSkill();
    }

    public void AttackOverTrigger()
    {
        attackOverTriggerCalled = true;
    }
}
