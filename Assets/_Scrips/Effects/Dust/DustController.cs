using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DustController : TI3NMono
{
    public void ReleaseToPool()
    {
        DustPool.Instance.Release(this.transform);
    }
}
