using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReleaseDust : TI3NMono, IReleaseObject
{
    [SerializeField] private DustController dustController;

    protected override void LoadComponents()
    {
        this.dustController = this.transform.parent.GetComponent<DustController>();
    }

    public void ReleaseObject()
    {
        this.dustController.ReleaseToPool();
    }
}

