using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class EnemyMovement : TI3NMono
{
    [SerializeField] private EnemyController enemyController;

    [SerializeField] private State state = State.idle;
    [SerializeField] private float dirLockAt = 1f;
    [SerializeField] private float speed = 5f;

    public float DirLockAt { get => this.dirLockAt; }
    public float Speed { get => this.speed; }

    protected override void LoadComponents()
    {
        this.enemyController = this.transform.parent.GetComponent<EnemyController>();
    }

    void Update()
    {
        this.UpdateMovement();
        this.UpdateAnimation();
    }

    protected virtual void UpdateMovement()
    {
        if (this.enemyController.Point.IsDeath())
        {
            return;
        }
        this.dirLockAt = this.enemyController.Rigidbody2D.velocity.x == 0 ? this.dirLockAt : this.enemyController.Rigidbody2D.velocity.x > 0 ? 1 : -1;
    }

    private void UpdateAnimation()
    {
        if (math.abs(this.enemyController.Rigidbody2D.velocity.y) > 0.1f)
        {
            this.state = this.enemyController.Rigidbody2D.velocity.y > 0.1f ? State.jump : State.fall;
        }
        else
        {
            this.state = this.enemyController.Rigidbody2D.velocity.x == 0 ? State.idle : State.run;
        }

        if (this.enemyController.Rigidbody2D.velocity.x != 0)
        {
            this.enemyController.SpriteRenderer.flipX = this.enemyController.Rigidbody2D.velocity.x < 0;
        }
        this.enemyController.Animator.SetInteger("state", (int)this.state);

    }
}
