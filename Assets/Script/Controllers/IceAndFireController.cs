using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceAndFireController : MonoBehaviour
{
    private PlayerStats playerStats;
    private Rigidbody2D rb;
    [SerializeField] float speed = 5f;
    [SerializeField] LayerMask groundLayer;

    private void Start()
    {
        playerStats = PlayerManager.instance.player.stats;
        rb = GetComponent<Rigidbody2D>();
        if(PlayerManager.instance.player.facingDirection == 1)
        {
            rb.SetRotation(0);
            rb.velocity = new Vector2(speed, 0);
        }
        else
        {
            rb.SetRotation(180);
            rb.velocity = new Vector2(-speed, 0);
        }
    }

    private void Update()
    {
        if (IsGround() || Mathf.Abs(PlayerManager.instance.player.transform.position.x - transform.position.x) > 30)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    { 
        if(collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Enemy>().DamageWithAin(playerStats.iceDamage.GetValue() + playerStats.fireDamage.GetValue(), 5, 1);
        }

    }

    private bool IsGround()
    {
        return Physics2D.Raycast(transform.position, Vector2.right, 0.1f, groundLayer);
    }
}
