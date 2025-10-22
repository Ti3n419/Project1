using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlayerMovement : TI3NMono
{

    [SerializeField] private PlayerController playerController;

    [SerializeField] private float speed = 5f;
    [SerializeField] private float forceJump = 5f;
    [SerializeField] private LayerMask layerGround;

    [SerializeField] private State state = State.idle;

    [SerializeField] private float timeSpawnDust = 0.2f;
    [SerializeField] private float _timeSpawnDust = 0f;

    protected override void LoadComponents()
    {
        this.playerController = this.transform.parent.GetComponent<PlayerController>();
        this.layerGround = 1 << LayerMask.NameToLayer("Ground");
    }

    void Update()
    {
        this.UpdateAnimation();
        Debug.DrawRay(this.transform.parent.position, this.transform.parent.forward, Color.yellow);
    }

    private void FixedUpdate()
    {

        this.UpdateMovement();
    }

    private void UpdateMovement()
    {
        if (this.playerController.Point.IsDeath())
        {
            return;
        }
        float dir = InputManager.Instance.DirMove;
        if (dir != 0)
        {
            this.playerController.RigidbodyPlayer.velocity = new Vector2(this.speed * dir, this.playerController.RigidbodyPlayer.velocity.y);
        }
        if (InputManager.Instance.IsJumped && this.IsGrounded())
        {
            this.playerController.RigidbodyPlayer.velocity = new Vector2(this.playerController.RigidbodyPlayer.velocity.x, this.forceJump);
        }
        this.SpawnDust();
    }

    private void SpawnDust()
    {
        this._timeSpawnDust += Time.deltaTime;
        if (this._timeSpawnDust >= this.timeSpawnDust)
        {
            if (this.state == State.run)
            {
                Vector3 pos = this.transform.parent.position;
                pos.y -= this.playerController.CapsuleColliderPlayer.bounds.size.y / 2;
                Quaternion rotation = this.transform.parent.rotation;
                if (InputManager.Instance.DirLookAt < 0)
                {
                    rotation.y = 180;
                }
                DustPool.Instance.Spawn(DustPool.Dust, pos, rotation);
            }
            this._timeSpawnDust = 0;
        }
    }

    private void UpdateAnimation()
    {
        float vMove = math.abs(this.playerController.RigidbodyPlayer.velocity.x);
        if (math.abs(this.playerController.RigidbodyPlayer.velocity.y) > 0.1f)
        {
            this.state = this.playerController.RigidbodyPlayer.velocity.y > 0.1f ? State.jump : State.fall;
        }
        else
        {
            this.state = vMove < 0.1f ? State.idle : State.run;
        }
        if (vMove > 0.1f)
        {
            this.playerController.SpriteRenderer.flipX = this.playerController.RigidbodyPlayer.velocity.x < 0;
        }
        this.playerController.AnimatorPlayer.SetInteger("state", (int)this.state);
    }
    private bool IsGrounded()
    {
        //Vector3 size = this.playerController.CapsuleColliderPlayer.bounds.size;
        //size.x /= 2;
        //return Physics2D.BoxCast(this.playerController.RigidbodyPlayer.transform.position,
        //  size, 0, Vector2.down, 0.1f, this.layerGround);
        Vector2 dir = new Vector2(0, -90);
        return Physics2D.Raycast(transform.position, dir, 0.5f, this.layerGround);
    }
    private void OnDrawGizmosSelected()
    {
        Vector2 dir = new Vector2(0, -90);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, dir.normalized * 0.5f);
    }
}
