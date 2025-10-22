using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : TI3NMono
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;
    [SerializeField] private BoxCollider2D boxCollider2D;
    [SerializeField] private Rigidbody2D rigidbody2D;
    [SerializeField] private EnemyMovement enemyMovement;
    [SerializeField] private SeekBomb seekBomb;
    [SerializeField] private Point point;

    public SpriteRenderer SpriteRenderer { get => this.spriteRenderer; }
    public Animator Animator { get => this.animator; }
    public BoxCollider2D BoxCollider2D { get => this.boxCollider2D; }
    public Rigidbody2D Rigidbody2D { get => this.rigidbody2D; }
    public EnemyMovement EnemyMovement { get => this.enemyMovement; }
    public SeekBomb SeekBomb { get => this.seekBomb; }
    public Point Point { get => this.point; }

    protected override void LoadComponents()
    {
        this.spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
        this.animator = this.GetComponentInChildren<Animator>();
        this.boxCollider2D = this.GetComponent<BoxCollider2D>();
        this.rigidbody2D = this.GetComponent<Rigidbody2D>();
        this.enemyMovement = this.GetComponentInChildren<EnemyMovement>();
        this.seekBomb = this.GetComponentInChildren<SeekBomb>();
        this.point = this.GetComponentInChildren<Point>();
    }

    public virtual void Injured(long dame)
    {
        if (this.point.IsDeath())
        {
            return;
        }
        this.StartHurt();
        this.point.Injured(dame);
    }

    public void EndHurt()
    {
        this.animator.SetTrigger("end_hurt");
    }

    public void EndAttack()
    {
        this.animator.SetTrigger("end_attack");
    }

    public void StartHurt()
    {
        this.animator.SetTrigger("begin_hurt");
    }

    public void StartDeath()
    {
        this.animator.SetTrigger("death");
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
        this.rigidbody2D.velocity = vector;
    }

}
