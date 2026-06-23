using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    #region Components
    public Animator animator { get; protected set; }
    public Rigidbody2D rb { get; protected set; }
    #endregion

    #region Variables
    [Header("Collition Check")]
    [SerializeField] protected Transform groundCheck;
    [SerializeField] protected float groundCheckRayLenth = 1.4f;
    [SerializeField] protected float jumpCheckDistance = 1;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckRayLenth = 0.1f;
    public Transform attackCheck;
    public float attackCheckRadius;

    public float stateTimer;

    public int facingDirection = 1;
    protected bool facingRight = true;
    #endregion

    protected virtual void Awake()
    {
        
    }

    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    protected virtual void Update()
    {
        
    }

    public bool IsGrounded() => Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckRayLenth, groundLayer);
    public bool IsWall() => Physics2D.Raycast(wallCheck.position, Vector2.right, wallCheckRayLenth, groundLayer);

    public void Flip()
    {
        facingDirection = -facingDirection;
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }
}
