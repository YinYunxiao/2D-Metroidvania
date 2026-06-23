using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordStateMachine
{
    public SwordState currentState;

    public void Initalize(SwordState _startState)
    {
        currentState = _startState;
        currentState.Enter();
    }

    public void ChangeState(SwordState _newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }
        currentState = _newState;
        currentState.Enter();
    }
}
