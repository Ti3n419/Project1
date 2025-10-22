using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : TI3NMono
{
    private static InputManager instance;

    public static InputManager Instance { get => InputManager.instance; }

    [SerializeField] private float dirMove = 0f;
    [SerializeField] private float dirLookAt = 1f;
    [SerializeField] private bool isJumped = false;
    [SerializeField] private bool isDownThrowedBomb = false;
    [SerializeField] private bool isUpThrowedBomb = false;

    public float DirMove { get => this.dirMove; }
    public float DirLookAt { get => this.dirLookAt; }
    public bool IsJumped { get => this.isJumped; }
    public bool IsDownThrowedBomb { get => this.isDownThrowedBomb; }
    public bool IsUpThrowedBomb { get => this.isUpThrowedBomb; }

    protected override void LoadInstances()
    {
        InputManager.instance = this;
    }

    void Update()
    {
        this.dirMove = Input.GetAxis("Horizontal");
        this.dirLookAt = this.dirMove == 0 ? this.dirLookAt : (this.dirMove > 0 ? 1 : -1)  ;
        //this.isJumped = Input.GetButtonUp("Jump");
        this.isJumped = Input.GetButton("Jump");
        this.isDownThrowedBomb = Input.GetKey(KeyCode.J);
        this.isUpThrowedBomb = Input.GetKeyUp(KeyCode.J);
    }
}
