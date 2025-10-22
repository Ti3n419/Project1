using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerPoint : Point
{
    [SerializeField] private PlayerController playerController;

    protected override void LoadComponents()
    {
        Debug.Log("Load component player");
        this.playerController = this.transform.parent.GetComponent<PlayerController>();
        this.hpBar = GameObject.Find("GameCanvas").GetComponentInChildren<Slider>();
    }

    protected override void LoadValues()
    {
        this.hpMax = 100;
        this.hp = 100;

        this.SetHpBar();
    }

    public override void Death()
    {
        this.playerController.StartDeath();
        Invoke("RestartGame", 2f);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(0);
    }
}
