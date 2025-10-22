using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEndAnimation : AbstractTI3NEndAnimation
{
    [SerializeField] protected EnemyController enemyController;

    protected override void LoadComponents()
    {
        this.enemyController = this.transform.parent.GetComponent<EnemyController>();
    }

    protected override void EndAnimation_1()
    {
        this.enemyController.EndHurt();
    }

    protected override void EndAnimation_2()
    {
        this.enemyController.EndAttack();
    }
}