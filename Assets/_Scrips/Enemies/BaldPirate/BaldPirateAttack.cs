using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaldPirateAttack : TI3NMono
{
    [SerializeField] private EnemyController enemyController;

    [SerializeField] private Ray2D ray;
    [SerializeField] private LayerMask layerPlayer;

    [SerializeField] private float time = 5f;
    [SerializeField] private float _time = 0f;

    protected override void LoadComponents()
    {
        this.enemyController = this.transform.parent.parent.GetComponent<EnemyController>();
        this.ray = new Ray2D();
        this.layerPlayer = 1 << LayerMask.NameToLayer("Player");
    }

    void Update()
    {
        this._time += Time.deltaTime;
        if(this._time >= this.time)
        {
            this._time = 0;
            this.enemyController.Animator.SetTrigger("begin_attack");
        }
    }
}
