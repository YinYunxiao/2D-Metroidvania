using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton : Enemy
{
    public new SkeletonStateMachine stateMachine { get; private set;}
    public EnemyFX enemyFX;
    
    #region States
    public SkeletonIdleState idleState { get; private set;}
    public SkeletonWalkState walkState { get; private set;}
    public SkeletonFindPlayerState findPlayerState { get; private set;}
    public SkeletonAttackState attackState { get; private set;}
    public SkeletonHitState hitState { get; private set;}
    public SkeletonDeadState deadState { get; private set;}
    public SkeletonFreezeState freezeState { get; private set;}
    #endregion

    #region Variables
    [Header("Move Info")]
    [SerializeField] public float walkSpeed = 1;
    [SerializeField] public float runSpeed = 1.5f;
    [SerializeField] public float walkTimeMin = 4;
    [SerializeField] public float walkTimeMax = 10;
    [SerializeField] public float idleTimeMin = 1;
    [SerializeField] public float idleTimeMax = 4;

    [Header("Attack Info")]
    [SerializeField] private float findFrontPlayerCheckRayLenth = 5;
    [SerializeField] private float findBackPlayerCheckRayLenth = 2;
    [SerializeField] private float playerCheckRayLenth = 1;

    public int attackDir;

    #endregion

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new SkeletonStateMachine();
        
        idleState = new SkeletonIdleState(this, stateMachine, "Idle");
        walkState = new SkeletonWalkState(this, stateMachine, "Walk");
        findPlayerState = new SkeletonFindPlayerState(this, stateMachine, "Run");
        attackState = new SkeletonAttackState(this, stateMachine, "Attack");
        hitState = new SkeletonHitState(this, stateMachine, "Hit");
        deadState = new SkeletonDeadState(this, stateMachine, "Dead");
        freezeState = new SkeletonFreezeState(this, stateMachine, "Freeze");
    }

    protected override void Start()
    {
        base.Start();
        enemyFX = GetComponent<EnemyFX>();
        stateMachine.Initialize(idleState);
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();

        if (dead)
        {
            Destroy(this.gameObject, 2);
            stateMachine.ChangeState(deadState);
        }

        

    }

    private void OnDrawGizmos()
    {
        //Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckRayLenth));
        //Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckRayLenth * facingDirection, wallCheck.position.y));
        //Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + playerCheckRayLenth * facingDirection, wallCheck.position.y));
        //Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x, wallCheck.position.y - groundCheckRayLenth));
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x + findFrontPlayerCheckRayLenth*facingDirection, groundCheck.position.y));
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x - findBackPlayerCheckRayLenth*facingDirection, groundCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }

    

    public bool CanFindPlayer()
    {
        return Physics2D.Raycast(groundCheck.position, Vector2.right * facingDirection, findFrontPlayerCheckRayLenth, playerLayer)
                || Physics2D.Raycast(groundCheck.position, Vector2.left * facingDirection, findBackPlayerCheckRayLenth, playerLayer);
    }

    public bool IsPlayer()
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.right * facingDirection, playerCheckRayLenth, playerLayer);
    }

    public bool ForwardIsGround()
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.down, groundCheckRayLenth, groundLayer);
    }

    public void AttackOverTrigger()
    {
        stateMachine.currentState.AttackOverTrigger();
    }

    public void HitOverTrigger()
    {
        stateMachine.currentState.HitOverTrigger();
    }

    public void AttackedPlayer()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius, playerLayer);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].GetComponent<Player>() != null)
                colliders[i].GetComponent<Player>().Damage(stats.currentAttackDamage, this);
        }
    }

    public void Damage(float _damage)
    {
        stats.damageTaken += _damage;
        if ((int)stats.damageTaken >= (int)stats.maxHP.GetValue())
        {
            dead = true;
            PlayerManager.instance.player.stats.AddXP(stats.XPBonus);
            GetComponent<ItemDrop>().Drop();
        }
    }

    public override void DamageWithAin(float _damage, int _attackDir)
    {
        if (!dead)
        {
            Damage(_damage);
            stateMachine.ChangeState(hitState);
            SetVelocity(_attackDir * 0.5f, 4);
        }
    }

    public override void DamageWithAin(float _damage, int _count, float _timelag)
    {
        StartCoroutine(MutiDamageWithAin(_damage, _count, _timelag));
    }
    private IEnumerator MutiDamageWithAin(float _damage, int _count, float _timelag)
    {
        for(int i = 0; i < _count; i++)
        {
            DamageWithAin(_damage, 0);
            yield return new WaitForSeconds(_timelag);
        }
    }


    public override void DamageWithNoAin(float _damage)
    {
        if (!dead)
        {
            Damage(_damage);
        }
    }

    public override void DamageWithNoAin(float _damage, int _count, float _timelag)
    {
        StartCoroutine(MutiDamageWithNoAin(_damage, _count, _timelag));
    }
    private IEnumerator MutiDamageWithNoAin(float _damage, int _count, float _timelag)
    {
        for (int i = 0; i < _count; i++)
        {
            DamageWithNoAin(_damage);
            yield return new WaitForSeconds(_timelag);
        }
    }

    public override void Freeze()
    {
        stateMachine.ChangeState(freezeState);
    }

    public IEnumerator SlowDown()
    {
        float walkSpeed = this.walkSpeed;
        float runSpeed = this.runSpeed;
        this.walkSpeed = 0.5f * walkSpeed;
        this.runSpeed = 0.5f * runSpeed;
        enemyFX.spriteRenderer.color = Color.blue;
        yield return new WaitForSeconds(5);
        enemyFX.spriteRenderer.color = Color.white;
        this.walkSpeed = walkSpeed;
        this.runSpeed = runSpeed;
    }

    public override void Fired()
    {
        DamageWithNoAin(PlayerManager.instance.player.stats.fireDamage.GetValue(), 5, 1);
    }
}
