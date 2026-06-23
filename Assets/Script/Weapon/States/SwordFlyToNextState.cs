using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordFlyToNextState : SwordState
{
    private Enemy currentEnemy;
    private Enemy nextEnemy;
    private float timer = 0;

    public SwordFlyToNextState(Sword _sword, SwordStateMachine _stateMachine, string _animBoolName) : base(_sword, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Initialize();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (currentEnemy == nextEnemy||nextEnemy == null)
            CheckNextEnemy();

        if (nextEnemy != null && SkillManager.instance.throwSwordCombo.durationTimer > 0 && currentEnemy != nextEnemy)
            MoveToNextEnemy();
        else
            stateMachine.ChangeState(sword.flyInState);

        CheckHit();

    }

    private void CheckNextEnemy()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapCircleAll(currentEnemy.transform.position, SkillManager.instance.throwSwordCombo.comboRadius);
        for (int i = 0; i < collider2Ds.Length; i++)
        {
            Enemy enemy = collider2Ds[i].GetComponent<Enemy>();
            if (enemy != null && enemy.dead == false)
            {
                if (enemy != currentEnemy)
                {
                    if (nextEnemy == null)
                        nextEnemy = enemy;
                    else if (nextEnemy != null)
                        if ((enemy.transform.position - currentEnemy.transform.position).magnitude < (nextEnemy.transform.position - currentEnemy.transform.position).magnitude)
                            nextEnemy = enemy;
                }
            }
        }
        timer = 0;
    }

    private void CheckHit()
    {
        // 检测剑周围的敌人
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            sword.transform.position,
            sword.checkRadius,
            LayerMask.GetMask("Enemy")
        );

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null && enemy == nextEnemy && !enemy.dead && timer > SkillManager.instance.throwSwordCombo.secondPerAttack)
            {
                SkillManager.instance.throwSwordCombo.comboCount++;
                foreach (Collider2D collider2D in hits)
                {
                    collider2D.GetComponent<Enemy>().DamageWithAin(
                    SkillManager.instance.throwSwordCombo.damage * Mathf.Pow(SkillManager.instance.throwSwordCombo.comboBonus, SkillManager.instance.throwSwordCombo.comboCount),
                    0);
                }
                
                currentEnemy = enemy;
                nextEnemy = null;
            }
        }
    }

    private void MoveToNextEnemy()
    {
            timer += Time.deltaTime;
            Vector3 distance = nextEnemy.transform.position - currentEnemy.transform.position;
            Vector3 movement = distance * timer / SkillManager.instance.throwSwordCombo.secondPerAttack;
            sword.transform.position = movement + currentEnemy.transform.position;
    }

    private void Initialize()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapCircleAll(sword.transform.position, SkillManager.instance.throwSwordCombo.comboRadius);
        for (int i = 0; i < collider2Ds.Length; i++)
        {
            Enemy enemy = collider2Ds[i].GetComponent<Enemy>();
            if (enemy != null)
                if (currentEnemy == null)
                    currentEnemy = enemy;
                else if (currentEnemy != null)
                    if ((enemy.transform.position - sword.transform.position).magnitude < (currentEnemy.transform.position - sword.transform.position).magnitude)
                        currentEnemy = enemy;
        }
        nextEnemy = null;
    }
}
