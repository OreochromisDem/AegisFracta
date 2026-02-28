using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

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

    [Header("Health System")] 
    public int maxHealth = 3;
    public int currentHealth;
    public Image[] heartImages;

    [Header("UI Settings")]
    public GameObject interactUI;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    
    public Transform playerModel;
    private Transform cameraMainTransform;
    private GameObject artifactNearMe;
    public GameObject meleeHitbox;
    public float attackDuration = 0.2f;
    private bool isAttacking = false;

    [Header("Game State")] public bool hasArtifact = false;
    
    // Variável para armazenar a velocidade vertical (pulo/gravidade)
    private Vector3 velocity;
    
    // Referência para a classe gerada pelo Input System
    private InputSystem_Actions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        currentHealth = maxHealth;
        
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

    private void Start()
    {
        //Trava o mouse no centro da tela e esconde a setinha
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += TryInteract;

        inputActions.Player.Attack.performed += TryAttack;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        inputActions.Player.Interact.performed -= TryInteract;

        inputActions.Player.Attack.performed -= TryAttack;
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

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Artifact"))
        {
            artifactNearMe = other.gameObject;
            
            if(interactUI != null) interactUI.SetActive(true);
            Debug.Log("Você esta perto do artefato, pressione E para ativar");
        }
        if (other.CompareTag("Finish"))
        {
            if (hasArtifact == true)
            {
                Debug.Log("Mission OK");
                if(winPanel != null) winPanel.SetActive(true);
                EndGame();
            }
            else
            {
                Debug.Log("Acesso negado.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Artifact"))
        {
            artifactNearMe = null;
            if(interactUI != null) interactUI.SetActive(false);
            Debug.Log("Se afastou do artefato");
        }
    }

    private void TryInteract(InputAction.CallbackContext context)
    {
        if(artifactNearMe == null) return;
        
        hasArtifact = true;
        Debug.Log("Você coletou o artefato.");
        
        if(interactUI != null) interactUI.SetActive(false);
        
        Destroy(artifactNearMe);
        
        artifactNearMe = null;
    }

    private void TryAttack(InputAction.CallbackContext context)
    {
        // Só ataca se não estivermos no meio de um ataque e se a Hitbox existir
        if (!isAttacking && meleeHitbox != null)
        {
            isAttacking = true;
            meleeHitbox.SetActive(true);
            
            Invoke(nameof(EndAttack),attackDuration);
        }
    }

    private void EndAttack()
    {
        meleeHitbox.SetActive(false);
        isAttacking = false;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log("Vida restante: " + currentHealth);

        UpdateHealthUI();
        
        if (currentHealth <= 0)
        {
            Die();
            
        }
    }

    private void Die()
    {
        if(gameOverPanel != null) gameOverPanel.SetActive(true);
        EndGame();
    }
    
    private void UpdateHealthUI()
    {
       //Passa por todos os corações da nossa lista
       for (int i = 0; i < heartImages.Length; i++)
       {
           if (i < currentHealth)
           {
               heartImages[i].enabled = true;
           }
           else
           {
               heartImages[i].enabled= false;
           }
       }
        
    }

    private void EndGame()
    {
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        this.enabled = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}