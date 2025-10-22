using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombPool : AbstractTI3NPool
{
    [SerializeField] private static BombPool instance;

    public static BombPool Instance { get => BombPool.instance; }

    public const string Bomb = "Bomb";

    protected override void LoadInstances()
    {
        BombPool.instance = this;
    }

    public override Transform Spawn(string prefabName, Vector3 spawnPos, Quaternion rotation)
    {
        Transform bomb = base.Spawn(prefabName, spawnPos, rotation);
        BombController bombController = bomb.GetComponent<BombController>();
        bombController.BombExplotion.ResetBomb();
        return bomb;
    }
}
