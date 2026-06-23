using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour,IGameDataManager
{
    public static GameDataManager instance;

    private GameData gameData;

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    public void NewGame()
    {
        gameData = new GameData();
    }

    public void SaveData()
    {
        //gameData to json
    }

    public void LoadData()
    {
        //if(json == null) NewGame();
        //json to gameData
    }

    public void SaveData(GameData gameData)
    {
        throw new System.NotImplementedException();
    }

    public void LoadData(ref GameData gameData)
    {
        throw new System.NotImplementedException();
    }
}
