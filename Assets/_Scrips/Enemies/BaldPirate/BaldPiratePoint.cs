using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BaldPiratePoint : Point
{
    [SerializeField] private EnemyController enemyController;

    [SerializeField] private bool isShowHpBar = false;
    [SerializeField] private float timeShowHpBar = 2f;
    [SerializeField] private float _timeShowHpBar = 2f;

    protected override void LoadComponents()
    {
        this.enemyController = this.transform.parent.GetComponent<EnemyController>();
        this.hpBar = this.GetComponentInChildren<Slider>();
        this.hpBar.gameObject.SetActive(false);
    }

    public override void Injured(long dame)
    {
        if (this.IsDeath())
        {
            return;
        }
        base.Injured(dame);
    }

    private void Update()
    {
        if (this.isShowHpBar)
        {
            this._timeShowHpBar += Time.deltaTime;
            if(this._timeShowHpBar >= this.timeShowHpBar)
            {
                this.isShowHpBar = false;
                this.hpBar.gameObject.SetActive(false);
            }
        }
    }

    public override void SetHpBar()
    {
        base.SetHpBar();
        this._timeShowHpBar = 0f;
        this.isShowHpBar = true;
        this.hpBar.gameObject.SetActive(true);
    }

    protected override void LoadValues()
    {
        this.hpMax = 100;
        this.hp = 100;
        this.SetHpBar();
    }

    public override void Death()
    {
        this.enemyController.StartDeath();
        this.enemyController.Rigidbody2D.bodyType = RigidbodyType2D.Static;
        Invoke("LoadWinningScene", 2);
    }
    protected void LoadWinningScene() 
    {
        SceneManager.LoadScene(2);
    }
}
