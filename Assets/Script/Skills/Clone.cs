using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clone : Skill
{
    [SerializeField] private float radius;
    [SerializeField] private GameObject clonePrefab;
    private GameObject newClone;
    private bool cloneUsed = false;

    protected override void Update()
    {
        base.Update();
        if (durationTimer <= 0 && cloneUsed)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(newClone.transform.position, radius);
            foreach (Collider2D collider in colliders)
            {
                if (collider.GetComponent<Enemy>() != null)
                    collider.GetComponent<Enemy>().playerTransform = PlayerManager.instance.player.transform;
            }
            cloneUsed = false;
            Destroy(newClone);
        }
    }

    public override void UseSkill()
    {
        base.UseSkill();
        newClone = Instantiate(clonePrefab);
        newClone.transform.position = PlayerManager.instance.player.transform.position;
        cloneUsed = true;

        // 范围内的敌人会被克隆体吸引
        Collider2D[] colliders = Physics2D.OverlapCircleAll(newClone.transform.position, radius);
        foreach (Collider2D collider in colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
                collider.GetComponent<Enemy>().playerTransform = newClone.transform;
        }
    }
}
