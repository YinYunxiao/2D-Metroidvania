using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayingState : GameState
{
    public GamePlayingState(GameStateManager _gameStateManager, GameStateMachine stateMachine) : base(_gameStateManager, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        gameStateManager.playingUI.SetActive(true);
        gameStateManager.pauseUI.SetActive(false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        Time.timeScale = 1;
    }
}
