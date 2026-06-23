using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordState
{
    protected SwordStateMachine stateMachine;
    protected Sword sword;
    protected string animBoolName;


    public SwordState(Sword _sword, SwordStateMachine _stateMachine,  string _animBoolName)
    {
        sword = _sword;
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        sword.animator.SetBool(animBoolName, true);
    }

    public virtual void Exit()
    {
        sword.animator.SetBool(animBoolName, false);
    }

    public virtual void Update()
    {

    }
}
