using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_PlayerInfo : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI pointsCanUse;
    [SerializeField] private TextMeshProUGUI strength;
    [SerializeField] private TextMeshProUGUI agility;
    [SerializeField] private TextMeshProUGUI vitality;

    [SerializeField] private TextMeshProUGUI maxHP;
    [SerializeField] private TextMeshProUGUI armor;

    [SerializeField] private TextMeshProUGUI baseAttack;
    [SerializeField] private TextMeshProUGUI fireAttack;
    [SerializeField] private TextMeshProUGUI iceAttack;
    [SerializeField] private TextMeshProUGUI lightningAttack;

    public static UI_PlayerInfo instance;
    private void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(this.gameObject);
    }

    public void UpdatePlayerInfo()
    { 
        pointsCanUse.text = PlayerManager.instance.player.stats.pointsCanUse.ToString();
        strength.text = PlayerManager.instance.player.stats.strength.ToString();
        agility.text = PlayerManager.instance.player.stats.agility.ToString();
        vitality.text = PlayerManager.instance.player.stats.vitality.ToString();

        maxHP.text = ((int)PlayerManager.instance.player.stats.maxHP.GetValue()).ToString();
        armor.text = ((int)PlayerManager.instance.player.stats.armor.GetValue()).ToString();

        baseAttack.text = ((int)PlayerManager.instance.player.stats.baseAttackDamage.GetValue()).ToString();
        fireAttack.text = ((int)PlayerManager.instance.player.stats.fireDamage.GetValue()).ToString();
        iceAttack.text = ((int)PlayerManager.instance.player.stats.iceDamage.GetValue()).ToString();
        lightningAttack.text = ((int)PlayerManager.instance.player.stats.lightningDamage.GetValue()).ToString();
    }
}
