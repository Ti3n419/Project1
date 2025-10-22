using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : TI3NMono
{
    [SerializeField] private Rigidbody2D rigidbodyPlayer;
    [SerializeField] private CapsuleCollider2D capsuleColliderPlayer;
    [SerializeField] private Animator animatorPlayer;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Point point;

    public Rigidbody2D RigidbodyPlayer { get => this.rigidbodyPlayer; }
    public CapsuleCollider2D CapsuleColliderPlayer { get => this.capsuleColliderPlayer; }
    public Animator AnimatorPlayer { get => this.animatorPlayer; }
    public SpriteRenderer SpriteRenderer { get => this.spriteRenderer; }
    public Point Point { get => this.point; }

    protected override void LoadComponents()
    {
        this.rigidbodyPlayer = this.GetComponent<Rigidbody2D>();
        this.capsuleColliderPlayer = this.GetComponent<CapsuleCollider2D>();
        this.animatorPlayer = this.GetComponentInChildren<Animator>();
        this.spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
        this.point = this.GetComponentInChildren<Point>();
    }

    public void EndHurt()
    {
        this.animatorPlayer.SetTrigger("end_hurt");
    }

    public void StartHurt()
    {
        this.animatorPlayer.SetTrigger("begin_hurt");
    }

    public void StartDeath()
    {
        this.animatorPlayer.SetTrigger("death");
    }

    public void Injured(long dame)
    {
        if (this.point.IsDeath())
        {
            return;
        }
        this.StartHurt();
        this.point.Injured(dame);
    }

    public void KnockBack(Transform bomb)
    {
        if (this.point.IsDeath())
        {
            return;
        }
        float distance = Vector2.Distance(this.transform.position, bomb.position);
        Vector2 vector = (this.transform.position - bomb.position) * (3 - distance);
        vector.y += 2;
        this.rigidbodyPlayer.velocity = vector;
    }

}
