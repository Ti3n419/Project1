using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TI3NMono : MonoBehaviour
{
    protected virtual void Start()
    {
        this.LoadComponents();
        this.LoadValues();
        this.LoadInstances();
    }

    private void Reset()
    {
        this.LoadComponents();
        this.LoadValues();
        this.LoadInstances();
    }

    protected virtual void LoadComponents()
    {

    }

    protected virtual void LoadValues()
    {

    }

    protected virtual void LoadInstances()
    {

    }
}
