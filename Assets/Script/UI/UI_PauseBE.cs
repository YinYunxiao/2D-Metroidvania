using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_PauseBE : MonoBehaviour
{
    private UI_PauseUIManager pauseUI;

    private void Start()
    {
        pauseUI = GetComponentInParent<UI_PauseUIManager>();
    }

    public void OnClickButtonInfo()
    {
        pauseUI.OpenInfo();
    }

    public void OnClickButtonInventroy()
    {
        pauseUI.OpenInventroy();
    }

    public void OnClickButtonCrafting()
    {
        pauseUI.OpenCrafting();
    }

    public void OnClickButtonSkill()
    {
        pauseUI.OpenSkill();
    }

    public void OnClickButtonOption()
    {
        pauseUI.OpenOption();
    }
}
