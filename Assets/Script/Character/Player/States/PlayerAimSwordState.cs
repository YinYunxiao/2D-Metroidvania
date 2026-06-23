using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAimSwordState : PlayerState
{
    private Vector2 startPoint;
    private Vector2 controlPoint;
    private Vector2 endPoint;
    private GameObject[] dots;
    public Vector2[] points;

    public PlayerAimSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        player.SetVelocity(0, player.rb.velocity.y);

        DotsUpdate();

        if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x > player.transform.position.x && player.facingDirection == -1)
            player.Flip();
        else if (Camera.main.ScreenToWorldPoint(Input.mousePosition).x < player.transform.position.x && player.facingDirection == 1)
            player.Flip();

        if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            points = new Vector2[dots.Length];
            for(int i = 0; i < dots.Length; i++)
            {
                points[i] = dots[i].transform.position;
            }
            SkillManager.instance.throwSword.UseSkill(points);
            DestroyDots();
            stateMachine.ChangeState(player.idleState);
        }

    }

    private void DotsUpdate()
    {
        startPoint = player.transform.position;
        endPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        controlPoint = (startPoint + endPoint) * 0.5f + Vector2.up * 5f;

        DestroyDots();

        if (startPoint != null && controlPoint != null && endPoint != null)
        {
            int dotsNumber = SkillManager.instance.throwSword.dotsNumber;
            dots = new GameObject[dotsNumber];
            for (int i = 0; i < dotsNumber; i++)
            {
                float t = i / (float)(dotsNumber-1);
                Vector2 point = CalculateBezierPoint(t);
                GameObject dot = GameObject.Instantiate(SkillManager.instance.throwSword.dotPrefab);
                dot.transform.position = point;
                dots[i] = dot;
            }
        }
    }

    private void DestroyDots()
    {
        if (dots != null)
        {
            for (int i = 0; i < dots.Length; i++)
            {
                GameObject.Destroy(dots[i]);
            }
        }
    }

    private Vector2 CalculateBezierPoint(float t)
    {
        // 二阶贝塞尔公式
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector2 point = uu * startPoint;           // (1-t)² * P0
        point += 2 * u * t * controlPoint;        // 2(1-t)t * P1
        point += tt * endPoint;                   // t² * P2

        return point;
    }
}
