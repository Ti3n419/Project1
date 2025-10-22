using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : TI3NMono
{
    [SerializeField] private Transform player;

    protected override void LoadComponents()
    {
        this.player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        this.transform.position = new Vector3(this.player.transform.position.x, this.player.transform.position.y, this.transform.position.z);
    }
}
