using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderStrikeController : MonoBehaviour
{
    [SerializeField] private float thunderRadius = 0.5f;
    private PlayerStats playerStats;

    private void Start()
    {
        playerStats = PlayerManager.instance.player.stats;
    }

    public void ThunderHit()
    {
        Collider2D[] collisions = Physics2D.OverlapCircleAll(transform.position, thunderRadius);
        foreach(Collider2D collision in collisions)
        {
            if (collision.GetComponent<Enemy>() != null)
            {
                collision.GetComponent<Enemy>().DamageWithAin(playerStats.lightningDamage.GetValue(),0);
            }
        }
    }
}
