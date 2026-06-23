using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonStateMachine : EnemyStateMachine
{
    public new SkeletonState currentState { get; private set;}

    public void Initialize(SkeletonState _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }

    public void ChangeState(SkeletonState _newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }
        currentState = _newState;
        currentState.Enter();
    }
}
