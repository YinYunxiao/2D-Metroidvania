using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Enemy : Character
{
    public EnemyStateMachine stateMachine { get; private set; }

    [Header("Attack Info")]
    [SerializeField] protected LayerMask playerLayer;
    [SerializeField] public float attackCooldown = 0.5f;
    public float attackCooldownTimer;
    [SerializeField] public float tracePlayerDistance = 10;
    public Transform playerTransform;
    public EnemyStats stats;

    public bool dead = false;

    public float timer;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        playerTransform = PlayerManager.instance.player.transform;
        stats = GetComponent<EnemyStats>();
    }

    protected override void Update()
    {
        base.Update();
        timer -= Time.deltaTime;
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        rb.velocity = new Vector2(_xVelocity, _yVelocity);
    }

    public virtual void DamageWithAin(float _damage, int _attackDir){ }
    public virtual void DamageWithAin(float _damage, int _count, float _time) { }

    public virtual void DamageWithNoAin(float _damage){ }
    public virtual void DamageWithNoAin(float _damage, int _count, float _time) { }

    public virtual void Freeze()
    {
        
    }

    public virtual void Fired()
    {

    }
}
