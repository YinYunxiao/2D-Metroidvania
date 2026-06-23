using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePauseState : GameState
{
    public GamePauseState(GameStateManager _gameStateManager, GameStateMachine stateMachine) : base(_gameStateManager, stateMachine)
    {
    }

    public override void Enter()
    {
        base.Enter();
        gameStateManager.pauseUI.SetActive(true);
        UI_PlayerInfo.instance.UpdatePlayerInfo();
        gameStateManager.playingUI.SetActive(false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        Time.timeScale = 0;
    }
}
