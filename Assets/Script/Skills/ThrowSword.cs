using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowSword : Skill
{
    public float throwSpeed;
    public float comeBackSpeed = 5;
    [SerializeField] private GameObject swordPrefab;
    public GameObject dotPrefab;
    public int dotsNumber;
    
    private GameObject newsword;
    public Vector2[] path;

    private void Start()
    {
        damage = PlayerManager.instance.player.stats.baseAttackDamage.GetValue();
    }

    public void UseSkill(Vector2[] _path)
    {
        base.UseSkill();
        newsword = Instantiate(swordPrefab);
        newsword.transform.position = PlayerManager.instance.player.transform.position;
        path = _path;
    }

    public void DestroySword()
    {
        Destroy(newsword.gameObject);
    }
}
