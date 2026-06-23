using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_SkillInfo : MonoBehaviour
{
    private Skill skill;
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;

    public void SetSkill(Skill skill)
    {
        this.skill = skill;
        skillName.text = skill.skillName;
        skillDescription.text = skill.description;
    }
}
