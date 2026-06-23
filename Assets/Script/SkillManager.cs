using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SkillName
{
    Dash,
    Clone,
    ThrowSword,
    ThrowSwordCombo,
    FreezeEnemy
}

public class SkillManager : MonoBehaviour
{
    public static SkillManager instance;

    public GameObject skillInfoPrefab;

    public Dash dash;
    public Clone clone;
    public ThrowSword throwSword;
    public ThrowSwordCombo throwSwordCombo;
    public FreezeEnemy freezeEnemy;

    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    private void Start()
    {
        dash = GetComponent<Dash>();
        clone = GetComponent<Clone>();
        throwSword = GetComponent<ThrowSword>();
        throwSwordCombo = GetComponent<ThrowSwordCombo>();
        freezeEnemy = GetComponent<FreezeEnemy>();
    }

    public void Initialize()
    {
        Start();
    }

    public Skill GetSkill(SkillName _skillName)
    {
        switch (_skillName)
        {
            case SkillName.Dash:
                return dash;
            case SkillName.Clone:
                return clone;
            case SkillName.ThrowSword:
                return throwSword;
            case SkillName.ThrowSwordCombo:
                return throwSwordCombo;
            case SkillName.FreezeEnemy:
                return freezeEnemy;
        }
        Debug.LogError("Skill not found");
        return null;
    }
}
