using UnityEngine;

public class Player : Character
{

    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerStats stats;
    private PlayerFX playerFX;

    #region States
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerInTheAirState inTheAirState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerAttack1State attack1State { get; private set; }
    public PlayerAttack2State attack2State { get; private set; }
    public PlayerAttack3State attack3State { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerAimSwordState aimSwordState { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    #endregion

    #region Variables
    [Header("Move Info")]
    [SerializeField] public float moveSpeed = 8;

    [Header("Jump Info")]
    [SerializeField] public float jumpForce = 15;
    [SerializeField] public float wallJumpXVelocity = 10;

    [Header("Attack Info")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] public int comboCount = 0;
    [SerializeField] public int mouseClickCount = 0;
    [SerializeField] public float comboTime = 0.75f;
    [SerializeField] public float comboTimer;

    [Header("Rigibody Info")]
    [SerializeField] public float gravityScale = 4;

    public bool dead = false;
    #endregion

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        inTheAirState = new PlayerInTheAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        attack1State = new PlayerAttack1State(this, stateMachine, "Attack1");
        attack2State = new PlayerAttack2State(this, stateMachine, "Attack2");
        attack3State = new PlayerAttack3State(this, stateMachine, "Attack3");
        wallSlideState = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "Jump");
        aimSwordState = new PlayerAimSwordState(this, stateMachine, "AimSword");
        deadState = new PlayerDeadState(this, stateMachine, "Dead");
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
        playerFX = GetComponent<PlayerFX>();
        stats = GetComponent<PlayerStats>();
    }

    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();

        if (Input.GetKeyDown(KeyCode.Q))
        {
            UseFlask();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, new Vector3(groundCheck.position.x, groundCheck.position.y - groundCheckRayLenth));
        Gizmos.DrawLine(wallCheck.position, new Vector3(wallCheck.position.x + wallCheckRayLenth, wallCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        rb.velocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }

    public bool CanJump() => Physics2D.Raycast(groundCheck.position + new Vector3(jumpCheckDistance, 0, 0), Vector2.down, groundCheckRayLenth, groundLayer)
        || Physics2D.Raycast(groundCheck.position - new Vector3(jumpCheckDistance, 0, 0), Vector2.down, groundCheckRayLenth, groundLayer);

    public void FlipController(float _x)
    {
        if (_x > 0 && !facingRight || _x < 0 && facingRight)
            Flip();
    }

    public void AttackOverTrigger()
    {
        stateMachine.currentState.AttackOverTrigger();
    }

    public void AttackedEnemy1()
    {
        Attack(stats.currentAttackDamage, facingDirection);
    }

    public void AttackedEnemy2()
    {
        Attack(stats.currentAttackDamage * stats.attack2Bonus.GetValue(), facingDirection);
    }

    public void AttackedEnemy3()
    {
        Attack(stats.currentAttackDamage * stats.attack3Bonus.GetValue(), facingDirection);
    }

    private void Attack(float _damage, int _attackDirection)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius, enemyLayer);

        foreach (Collider2D collider in colliders)
        {
            if (collider.GetComponent<Enemy>() != null)
                collider.GetComponent<Enemy>().DamageWithAin(_damage, _attackDirection);
        }

        if (Inventory.instance.GetEquipment(EquipmentType.Weapon))
            Inventory.instance.GetEquipment(EquipmentType.Weapon).ExecuteEffects(colliders, _damage);
    }

    public void Damage(float _damage, Enemy _enemy)
    {
        if (!dead)
        {
            stats.damageTaken += _damage - stats.armor.GetValue();
            if (Inventory.instance.GetEquipment(EquipmentType.Armor))
                Inventory.instance.GetEquipment(EquipmentType.Armor).ExecuteEffects(_damage, _enemy);
        }

        playerFX.StartCoroutine("HitFX");

        if ((int)stats.damageTaken >= (int)stats.maxHP.GetValue() && !dead)
        {
            dead = true;
            stateMachine.ChangeState(deadState);
            Inventory.instance.RemoveAllItem();
        }
    }

    public void UseFlask()
    {
        Inventory.instance.GetEquipment(EquipmentType.Flask).ExecuteEffects();
        Inventory.instance.ThrowAwayFlask();
    }
}
