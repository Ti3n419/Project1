using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DustPool : AbstractTI3NPool
{
    [SerializeField] private static DustPool instance;

    public static DustPool Instance { get => DustPool.instance; }

    public const string Dust = "Dust";

    protected override void LoadInstances()
    {
        DustPool.instance = this;
    }
}

