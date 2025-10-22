using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombPoint : Point
{
    protected override void LoadValues()
    {
        this.dame = 30;
    }

    public override void SetHpBar()
    {
    }
}
