using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGameDataManager
{
    void SaveData(GameData gameData);
    void LoadData(ref GameData gameData);
}
