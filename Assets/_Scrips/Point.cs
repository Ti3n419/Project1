using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public abstract class Point : TI3NMono
{

    [SerializeField] protected Slider hpBar;

    [SerializeField] protected long hp;
    [SerializeField] protected long hpMax;

    [SerializeField] protected long dame;

    public virtual long GetDameAttack()
    {
        return this.dame;
    }

    public virtual void Injured(long dame)
    {
        this.hp -= dame;
        if(this.hp < 0)
        {
            this.hp = 0;
        }
        this.SetHpBar();
        if (this.IsDeath())
        {
            this.Death();
        }
    }

    public virtual void SetHpBar()
    {
        float percent = (float)this.hp / this.hpMax * 100;
        hpBar.value = percent;
    }

    public bool IsDeath()
    {
        return this.hp <= 0;
    }

    public virtual void Death()
    {

    }
}
