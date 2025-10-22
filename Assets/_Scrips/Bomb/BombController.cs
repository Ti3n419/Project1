using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombController : TI3NMono
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidbodyBomb;
    [SerializeField] private CircleCollider2D circleColliderBomb;
    [SerializeField] private BombExplotion bombExplotion;
    [SerializeField] private Point point;

    public Animator Animator { get => this.animator; }
    public Rigidbody2D Rigidbody { get => this.rigidbodyBomb; }
    public BombExplotion BombExplotion { get => this.bombExplotion; }
    public Point Point { get => this.point; }

    protected override void LoadComponents()
    {
        this.animator = this.GetComponentInChildren<Animator>();
        this.rigidbodyBomb = this.GetComponent<Rigidbody2D>();
        this.circleColliderBomb = this.GetComponent<CircleCollider2D>();
        this.bombExplotion = this.GetComponentInChildren<BombExplotion>();
        this.point = this.GetComponentInChildren<Point>();
    }

    public void ReleaseToPool()
    {
        BombPool.Instance.Release(this.transform);
    }

    public bool IsExploted()
    {
        return this.bombExplotion.Exploted;
    }
}
