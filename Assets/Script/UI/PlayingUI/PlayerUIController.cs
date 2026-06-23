using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIController : MonoBehaviour
{
    private PlayerStats playerStats;

    private Slider playerHPBar;
    private TextMeshProUGUI playerHPText;

    private Slider playerXPBar;
    private TextMeshProUGUI playerXPText;

    private TextMeshProUGUI playerLevelText;

    private void Start()
    {
        playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerHPBar = GetComponentInChildren<HPBar>().GetComponent<Slider>();
        playerHPText = playerHPBar.GetComponentInChildren<TextMeshProUGUI>();

        playerXPBar = GetComponentInChildren<XPBar>().GetComponent<Slider>();
        playerXPText = playerXPBar.GetComponentInChildren<TextMeshProUGUI>();

        playerLevelText = GetComponentInChildren<TextMeshProUGUI>();

    }

    private void Update()
    {
        playerHPBar.value = playerStats.currentHP / playerStats.maxHP.GetValue();
        playerHPText.text = ((int)playerStats.currentHP).ToString() + "/" + playerStats.maxHP.GetValue().ToString();

        playerXPBar.value = playerStats.XP / (float)(playerStats.level * 50f);
        playerXPText.text = playerStats.XP.ToString() + "/" + (playerStats.level * 50).ToString();

        playerLevelText.text = "Level\n" + playerStats.level;

    }
}
