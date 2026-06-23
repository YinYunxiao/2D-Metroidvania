using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    public SwordStateMachine stateMachine;

    public Animator animator { get; private set; }
    public Rigidbody2D rb { get; private set; }

    #region States
    public SwordFlyOutState flyOutState { get; private set; }
    public SwordFlyToNextState flyToNextState { get; private set; }
    public SwordFlyBackState flyInState { get; private set; }
    #endregion

    #region Variables
    public float checkRadius = 0.1f;
    public LayerMask groundLayer;
    #endregion

    protected void Awake()
    {
        stateMachine = new SwordStateMachine();

        flyOutState = new SwordFlyOutState(this, stateMachine, "FlyOut");
        flyToNextState = new SwordFlyToNextState(this, stateMachine, "FlyOut");
        flyInState = new SwordFlyBackState(this, stateMachine, "FlyBack");
    }

    protected void Start()
    {
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        stateMachine.Initalize(flyOutState);
    }

    protected void Update()
    {
        stateMachine.currentState.Update();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, SkillManager.instance.throwSwordCombo.comboRadius);
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        rb.velocity = new Vector2(_xVelocity, _yVelocity);
    }

    public bool IsGrounded()
    {
        return Physics2D.Raycast(transform.position, Vector2.down,checkRadius , groundLayer);
    }
}
