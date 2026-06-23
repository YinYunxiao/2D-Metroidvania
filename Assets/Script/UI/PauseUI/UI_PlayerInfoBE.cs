using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_PlayerInfoBE : MonoBehaviour
{
    public void StrengthPlus()
    {
        PlayerManager.instance.player.stats.StrengthPlus();
        UI_PlayerInfo.instance.UpdatePlayerInfo();
    }

    public void AgilityPlus()
    {
        PlayerManager.instance.player.stats.AgilityPlus();
        UI_PlayerInfo.instance.UpdatePlayerInfo();
    }

    public void VitalityPlus()
    {
        PlayerManager.instance.player.stats.VitalityPlus();
        UI_PlayerInfo.instance.UpdatePlayerInfo();
    }

    public void PointsReset()
    {
        PlayerManager.instance.player.stats.PointsReset();
        UI_PlayerInfo.instance.UpdatePlayerInfo();
    }
}
