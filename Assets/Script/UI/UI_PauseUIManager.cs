using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_PauseUIManager : MonoBehaviour
{
    private GameObject infoUI;
    private GameObject inventoryUI;
    private GameObject craftingUI;
    private GameObject skillUI;
    private GameObject optionUI;

    private Image infoButtonImg;
    private Image inventroyButtonImg;
    private Image craftingButtonImg;
    private Image skillButtonImg;
    private Image optionButtonImg;

    void Start()
    {
        infoUI = GameObject.Find("UI/PauseUI/InfoUI");
        inventoryUI = GameObject.Find("UI/PauseUI/InventroyUI");
        craftingUI = GameObject.Find("UI/PauseUI/CraftingUI");
        skillUI = GameObject.Find("UI/PauseUI/SkillUI");
        optionUI = GameObject.Find("UI/PauseUI/OptionUI");

        infoButtonImg = GameObject.Find("UI/PauseUI/InfoButton").GetComponent<Image>();
        inventroyButtonImg = GameObject.Find("UI/PauseUI/InventroyButton").GetComponent<Image>();
        craftingButtonImg = GameObject.Find("UI/PauseUI/CraftingButton").GetComponent<Image>();
        skillButtonImg = GameObject.Find("UI/PauseUI/SkillButton").GetComponent<Image>();
        optionButtonImg = GameObject.Find("UI/PauseUI/OptionButton").GetComponent<Image>();

        OpenInfo();
    }

    public void OpenInfo()
    {
        infoUI.SetActive(true);
        infoButtonImg.color = Color.gray;
        inventoryUI.SetActive(false);
        inventroyButtonImg.color = Color.white;
        craftingUI.SetActive(false);
        craftingButtonImg.color = Color.white;
        skillUI.SetActive(false);
        skillButtonImg.color = Color.white;
        optionUI.SetActive(false);
        optionButtonImg.color = Color.white;

        UI_PlayerInfo.instance.UpdatePlayerInfo();
    }

    public void OpenInventroy()
    {
        infoUI.SetActive(false);
        infoButtonImg.color = Color.white;
        inventoryUI.SetActive(true);
        inventroyButtonImg.color = Color.gray;
        craftingUI.SetActive(false);
        craftingButtonImg.color = Color.white;
        skillUI.SetActive(false);
        skillButtonImg.color = Color.white;
        optionUI.SetActive(false);
        optionButtonImg.color = Color.white;
    }

    public void OpenCrafting()
    {
        infoUI.SetActive(false);
        infoButtonImg.color = Color.white;
        inventoryUI.SetActive(false);
        inventroyButtonImg.color = Color.white;
        craftingUI.SetActive(true);
        craftingButtonImg.color = Color.gray;
        skillUI.SetActive(false);
        skillButtonImg.color = Color.white;
        optionUI.SetActive(false);
        optionButtonImg.color = Color.white;
    }

    public void OpenSkill()
    {
        infoUI.SetActive(false);
        infoButtonImg.color = Color.white;
        inventoryUI.SetActive(false);
        inventroyButtonImg.color = Color.white;
        craftingUI.SetActive(false);
        craftingButtonImg.color = Color.white;
        skillUI.SetActive(true);
        skillButtonImg.color = Color.gray;
        optionUI.SetActive(false);
        optionButtonImg.color = Color.white;
    }

    public void OpenOption()
    {
        infoUI.SetActive(false);
        infoButtonImg.color = Color.white;
        inventoryUI.SetActive(false);
        inventroyButtonImg.color = Color.white;
        craftingUI.SetActive(false);
        craftingButtonImg.color = Color.white;
        skillUI.SetActive(false);
        skillButtonImg.color = Color.white;
        optionUI.SetActive(true);
        optionButtonImg.color = Color.gray;
    }
}
