using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombExplotion : TI3NMono
{
    [SerializeField] private BombController bombController;

    [SerializeField] private float timeTargetExplotion = 5f;
    [SerializeField] private float timeExplotion = 0f;
    [SerializeField] private bool exploted = false;

    public bool Exploted { get => this.exploted; }

    protected override void LoadComponents()
    {
        this.bombController = this.transform.parent.parent.GetComponent<BombController>();
    }

    public void ResetBomb()
    {
        this.timeExplotion = 0f;
        this.exploted = false;
    }

    private void Update()
    {
        if (this.exploted)
        {
            return;
        }
        this.timeExplotion += Time.deltaTime;
        if (this.timeExplotion >= this.timeTargetExplotion)
        {
            this.Explotion();
        }
    }
    public void Explotion()
    {
        if (this.exploted)
        {
            return;
        }
        this.exploted = true;
        this.bombController.Animator.SetTrigger("explotion");
        this.bombController.Rigidbody.velocity = new Vector2(0,0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            playerController.Injured(this.bombController.Point.GetDameAttack());
            playerController.KnockBack(this.bombController.Rigidbody.transform);
        }
        else if (collision.gameObject.CompareTag("Bomb"))
        {
            BombController bombController = collision.gameObject.GetComponent<BombController>();
            bombController.BombExplotion.Explotion();
        } else
        {
            if(collision.gameObject.CompareTag("Bald Pirate"))
            {
                EnemyController enemyController = collision.gameObject.GetComponent<EnemyController>();
                enemyController.Injured(this.bombController.Point.GetDameAttack());
                enemyController.KnockBack(this.bombController.Rigidbody.transform);
            }
        }
    }
}
