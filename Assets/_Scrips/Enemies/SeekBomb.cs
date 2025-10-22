using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeekBomb : TI3NMono
{
    [SerializeField] protected Transform parentEnemy;
    [SerializeField] protected EnemyController enemyController;
    [SerializeField] private LayerMask layerBomb;
    [SerializeField] private Ray2D rayFront;
    [SerializeField] private Ray2D rayBehind;

    [SerializeField] protected List<Transform> bombsFound;

    [SerializeField] protected float distanceFindBomb = 0f;
    [SerializeField] private bool findBehind = true;
    [SerializeField] private bool debugRaycast = false;

    protected override void LoadComponents()
    {
        this.parentEnemy = this.transform.parent;
        this.enemyController = this.parentEnemy.GetComponent<EnemyController>();
        this.layerBomb = 1 << LayerMask.NameToLayer("Bomb");
        this.rayFront = new Ray2D();
        this.rayBehind = new Ray2D();
    }

    public virtual void Update()
    {
        if (this.enemyController.Point.IsDeath())
        {
            return;
        }
        this.FindBomb();
        this.UpdateBombsFound();
        this.DebugRaycast();
    }

    private void FindBomb()
    {
        this.rayFront.origin = this.parentEnemy.position;
        this.rayFront.direction = this.parentEnemy.right * this.enemyController.EnemyMovement.DirLockAt;
        this.rayBehind.origin = this.parentEnemy.position;
        this.rayBehind.direction = this.parentEnemy.right * this.enemyController.EnemyMovement.DirLockAt * -1;

        this.CheckRaycast(Physics2D.Raycast(rayFront.origin, rayFront.direction, this.distanceFindBomb, this.layerBomb));
        if (this.findBehind)
        {
            this.CheckRaycast(Physics2D.Raycast(rayBehind.origin, rayBehind.direction, this.distanceFindBomb, this.layerBomb));
        }
    }

    protected void CheckRaycast(RaycastHit2D hit)
    {
        if (hit.collider != null)
        {
            if (this.bombsFound.Contains(hit.transform))
            {
                return;
            }
            this.bombsFound.Add(hit.transform);
        }
    }

    protected virtual void UpdateBombsFound()
    {

    }

    private void DebugRaycast()
    {
        if (!this.debugRaycast)
        {
            return;
        }
        Debug.DrawRay(rayFront.origin, rayFront.direction * this.distanceFindBomb, Color.red);
        Debug.DrawRay(rayBehind.origin, rayBehind.direction * this.distanceFindBomb, Color.red);
    }


}
