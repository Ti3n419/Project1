using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerThrowBomb : TI3NMono
{
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Slider forceThrowSlider;
    [SerializeField] private Transform forceThrow;
    [SerializeField] private bool isHideForceThrow = true;

    [SerializeField] private float force = 0;
    [SerializeField] private float forceScale = 10f;
    [SerializeField] private float forceUp = 7f;

    protected override void LoadComponents()
    {
        this.playerController = this.transform.parent.GetComponent<PlayerController>();
        this.forceThrowSlider = this.GetComponentInChildren<Slider>();
        this.forceThrow = this.transform.GetChild(0);
        this.forceThrow.gameObject.SetActive(false);
    }

    void Update()
    {
        this.UpdateForceThrow();
    }

    private void UpdateForceThrow()
    {
        if (this.playerController.Point.IsDeath())
        {
            return;
        }
        //update luc nem, hien thi thanh luc
        if (InputManager.Instance.IsDownThrowedBomb)
        {
            this.force += Time.deltaTime;
            if (this.force > 1)
            {
                this.force = 1;
            }
            if (this.isHideForceThrow)
            {
                this.isHideForceThrow = false;
                this.forceThrow.gameObject.SetActive(true);
            }
            this.forceThrowSlider.value = this.force;
        }

        //nem bom, sau do an thanh luc
        if (InputManager.Instance.IsUpThrowedBomb)
        {
            this.ThrowBomb();
            if (!this.isHideForceThrow)
            {
                this.isHideForceThrow = true;
                this.forceThrow.gameObject.SetActive(false);
            }
            this.force = 0;
            this.forceThrowSlider.value = this.force;
        }
    }

    private void ThrowBomb()
    {
        Vector3 pos = new Vector3(this.transform.parent.position.x,
            this.transform.position.y + this.playerController.CapsuleColliderPlayer.bounds.size.y / 2
            , 0);
        Transform bomb = BombPool.Instance.Spawn(BombPool.Bomb, pos, this.transform.parent.rotation);
        BombController bombController = bomb.GetComponent<BombController>();
        float dirThrow = InputManager.Instance.DirLookAt;
        bombController.Rigidbody.velocity = new Vector2(dirThrow * this.force * this.forceScale, this.force * this.forceUp);
    }
}
