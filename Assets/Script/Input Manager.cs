using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public event EventHandler OnPlayerJump;
    public event EventHandler OnPlayerAttack;
    public static InputManager Instance {  get; private set; }
    private PlayerInput inputActions;
    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        inputActions = new PlayerInput();
        inputActions.Player.Enable();
        inputActions.Player.Jump.performed += Jump_performed;
        inputActions.Player.Attack.performed += Attack_performed;



    }

    private void Attack_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPlayerAttack?.Invoke(this,EventArgs.Empty);
    }

    private void Jump_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPlayerJump?.Invoke(this, EventArgs.Empty);
    }

    public float ValueMove() 
    {
        return inputActions.Player.Move.ReadValue<float>();
    }




}
