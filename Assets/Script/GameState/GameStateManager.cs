using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    private GameStateMachine stateMachine;

    #region States
    public GamePlayingState gamePlayingState { get; private set; }
    public GamePauseState gamePauseState { get; private set;}
    #endregion

    public GameObject playingUI;
    public GameObject pauseUI;

    protected virtual void Awake()
    {
        stateMachine = new GameStateMachine();

        gamePlayingState = new GamePlayingState(this,stateMachine);
        gamePauseState = new GamePauseState(this, stateMachine);
    }

    protected virtual void Start()
    {
        stateMachine.Initialize(gamePlayingState);

        playingUI.SetActive(true);
        pauseUI.SetActive(false);
    }

    protected virtual void Update()
    {
        stateMachine.currentState.Update();
    }

}
