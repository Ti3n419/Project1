using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEndAnimation : AbstractTI3NEndAnimation
{
    [SerializeField] private PlayerController playerController;

    protected override void LoadComponents()
    {
        this.playerController = this.transform.parent.GetComponent<PlayerController>();
    }

    protected override void EndAnimation_1()
    {
        this.playerController.EndHurt();
    }
}
