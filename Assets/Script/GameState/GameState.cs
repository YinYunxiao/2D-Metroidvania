using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameState
{
    protected GameStateManager gameStateManager;
    protected GameStateMachine stateMachine;

    public GameState(GameStateManager _gameStateManager, GameStateMachine stateMachine)
    {
        gameStateManager = _gameStateManager;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (stateMachine.currentState == gameStateManager.gamePlayingState)
                stateMachine.ChangeState(gameStateManager.gamePauseState);
            else
                stateMachine.ChangeState(gameStateManager.gamePlayingState);
        }
    }
}
