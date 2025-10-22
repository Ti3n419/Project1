using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BaldPirateSeekBomb : SeekBomb
{
    [SerializeField] private float distanceKickBomb = 0.3f;
    [SerializeField] private Transform bombIsKicked;
    [SerializeField] private bool isKicking = false;

    [SerializeField] private float timeKick = 5f;
    [SerializeField] private float _timeKick = 0f;

    protected override void UpdateBombsFound()
    {
        this._timeKick += Time.deltaTime;
        if(this._timeKick < this.timeKick)
        {
            return;
        }
        if (this.bombIsKicked != null)
        {
            BombController bombController = this.bombIsKicked.GetComponent<BombController>();
            if (bombController.IsExploted())
            {
                this.bombsFound.Remove(this.bombIsKicked);
                this.bombIsKicked = null;
                this.isKicking = false;
                return;
            }
            Vector2 targetPos = this.bombIsKicked.position;
            Vector2 currentPos = this.parentEnemy.position;
            float distance = Vector2.Distance(currentPos, targetPos);

            if (distance < this.distanceKickBomb)
            {
                if (this.isKicking)
                {
                    return;
                }
                this.isKicking = true;
                this.enemyController.Rigidbody2D.velocity = Vector2.zero;
                ((BaldPirateController)this.enemyController).StartKickBomb();
            }
            else if(distance < this.distanceFindBomb)
            {
                float speed = this.enemyController.EnemyMovement.Speed;
                Vector2 direction = (targetPos - currentPos).normalized;
                this.enemyController.Rigidbody2D.velocity = new Vector2(direction.x * speed, this.enemyController.Rigidbody2D.velocity.y);
            } else
            {
                this.bombIsKicked = null;
            }
        }
        else
        {
            if (this.bombsFound.Count == 0)
            {
                return;
            }
            Transform bomb = this.bombsFound[0];
            BombController bombController = bomb.GetComponent<BombController>();
            if (bombController.IsExploted() || Vector2.Distance(this.parentEnemy.position, bomb.position) > this.distanceFindBomb)
            {
                this.bombsFound.Remove(bomb);
                return;
            }
            this.bombIsKicked = bomb;
        }
    }

    public void KickBomb()
    {
        if (this.bombIsKicked == null)
        {
            return;
        }
        Vector2 targetPos = this.bombIsKicked.position;
        Vector2 currentPos = this.parentEnemy.position;
        Vector2 direction = (targetPos - currentPos).normalized;

        BombController bombController = this.bombIsKicked.GetComponent<BombController>();
        bombController.Rigidbody.velocity = new Vector2(direction.x * 10, 5);

        this.bombsFound.Remove(this.bombIsKicked);
        this.bombIsKicked = null;
        this.isKicking = false;

        this._timeKick = 0f;
    }



}