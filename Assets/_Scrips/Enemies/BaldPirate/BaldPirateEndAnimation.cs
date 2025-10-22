using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaldPirateEndAnimation : EnemyEndAnimation
{
    protected virtual void KickBomb()
    {
        ((BaldPirateSeekBomb)this.enemyController.SeekBomb).KickBomb();
    }

    protected virtual void EndKickBomb()
    {
        ((BaldPirateController)this.enemyController).EndKickBomb();
    }
}
