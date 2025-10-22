using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaldPirateController : EnemyController
{

    void Update()
    {

    }


    public void StartKickBomb()
    {
        this.Animator.SetTrigger("begin_kickbomb");
    }

    public void EndKickBomb()
    {
        this.Animator.SetTrigger("end_kickbomb");
    }
}
