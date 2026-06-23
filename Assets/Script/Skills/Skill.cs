using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    public string skillName;
    public string description;
    public bool skillUnlocked;

    [SerializeField] protected float cooldown;
    [SerializeField] public float damage;
    [SerializeField] protected float duration;

    public float cooldownTimer { get; protected set; }
    public float durationTimer { get; protected set; }

    protected virtual void Update()
    {
        cooldownTimer -= Time.deltaTime;
        durationTimer -= Time.deltaTime;
    }

    public virtual bool CanUseSkill()
    {
        if (!skillUnlocked)
        {
            Debug.Log(skillName + " Is Locked");
            return false;
        }
        else if(cooldownTimer > 0)
        {
            Debug.Log(skillName + " Is On Cooldown");
            return false;
        }
        return true;
    }

    public virtual void UseSkill()
    {
        Debug.Log(skillName + " Used");
        cooldownTimer = cooldown;
        durationTimer = duration;
    }
}
