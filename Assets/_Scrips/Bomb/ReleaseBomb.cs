using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReleaseBomb : TI3NMono, IReleaseObject
{
    [SerializeField] private BombController bombController;

    protected override void LoadComponents()
    {
        this.bombController = this.transform.parent.GetComponent<BombController>();
    }

    public void ReleaseObject()
    {
        this.bombController.ReleaseToPool();
    }
}
