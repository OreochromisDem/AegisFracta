using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Correção: Requer o CharacterController, não a própria classe
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")] 
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;

    [Header("References")]
    public CharacterController controller;

    public Transform playerModel;
    private Transform cameraMainTransform;
    
    // Variável para armazenar a velocidade vertical (pulo/gravidade)
    private Vector3 velocity;
    
    // Referência para a classe gerada pelo Input System
    private InputSystem_Actions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        
        // Inicializa a classe de inputs gerada
        inputActions = new ();

        if (Camera.main != null)
        {
            cameraMainTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("No main camera found");
        }

        if (playerModel == null)
        {
            Debug.LogError("No player model found");
        }
    }
    
    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    void Update()
    {
        ReadInput();
        HandleMovement();
        ApplyGravity();
    }

    private void ReadInput()
    {
        // Lê o valor Vector2 (x, y) da ação "Move" definida no asset
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        if (Camera.main == null || playerModel == null) return;

        Vector3 camForward = cameraMainTransform.forward;
        Vector3 camRight = cameraMainTransform.right;

        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * moveInput.y + camRight * moveInput.x;

        controller.Move(moveDir * (moveSpeed * Time.deltaTime));

        // Rotaciona apenas se houver movimento
        if (moveDir.sqrMagnitude > 0.05f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(playerModel.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }


    private void ApplyGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Mantém o player "grudado" no chão
        }
        
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}