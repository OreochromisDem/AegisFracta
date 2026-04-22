using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
// Correção: Requer o CharacterController, não a própria classe
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")] 
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float gravity = -9.81f;
    
    [Header("Áudio")]
    public AudioSource audioSource;
    public AudioClip attackSound;
    public AudioClip footstepSound;
    public AudioSource bgmSource;
    public float stepInterval = 0.2f;
    private float stepTimer = 0f;
    
    
    [Header("Visual effects")]
    public GameObject bloodParticlePrefab;
    
    
    [Header("References")]
    public CharacterController controller;

    [Header("Health System")] 
    public int maxHealth = 3;
    public int currentHealth;
    public Material healthOrbMaterial;
    public TextMeshProUGUI healthText;
    
    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.5f;
    public float dashStaminaCost = 50f;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private Vector3 dashDirection;

    [Header("Stamina System")] 
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaRegenRate = 20f;
    public Image StaminaBarFill;

    [Header("Regeneration Settings")] 
    public float timeToRegenOneHeart = 5f;
    public float delayAfterDamage = 3;
    private float lastDamageTime = 0f;
    private float healthRegenTimer = 0f;

    [Header("Rogue Lite level System")] 
    public int currentLevel = 1;

    public int currentXP = 0;
    
    public int xpToNextLevel = 5;
    
    public UpgradeManager upgradeManager;

    public Image xpBarFill;

    public float magnetRadius = 3f;
    
    
    [Header("Core loop - Extraction")]
    public GameObject artifactPrefab;
    public Transform[] artifactSpawnPoints;
    public int currentWave = 1;
        
    

    [Header("UI Settings")]
    public GameObject interactUI;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    
    public Transform playerModel;
    private Transform cameraMainTransform;
    private GameObject artifactNearMe;
    public GameObject meleeHitbox;
    public Transform attackPivot;
    public float attackDuration = 0.2f;
    private bool isAttacking = false;
    public TrailRenderer weaponTrail;

    [Header("Game State")] public bool hasArtifact = false;
    
    // Variável para armazenar a velocidade vertical (pulo/gravidade)
    private Vector3 velocity;
    
    // Referência para a classe gerada pelo Input System
    private InputSystem_Actions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        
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
        
        RespawnArtifact();
        UpdateHealthUI();
    }
    
    private void OnEnable()
    {
        inputActions.Player.Enable();
        inputActions.Player.Interact.performed += TryInteract;

        inputActions.Player.Attack.performed += TryAttack;
        inputActions.Player.Dash.performed += TryDash;
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
        inputActions.Player.Interact.performed -= TryInteract;

        inputActions.Player.Attack.performed -= TryAttack;
        inputActions.Player.Dash.performed -= TryDash;
    }

    void Update()
    {
        ReadInput();
        HandleMovement();
        ApplyGravity();
        HandleRegeneration();
    }

    private void ReadInput()
    {
        // Lê o valor Vector2 (x, y) da ação "Move" definida no asset
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
    }

    private void HandleMovement()
    {
        if (Camera.main == null || playerModel == null) return;
        if (!isAttacking)
        {
            if (isDashing)
            {
                //Empura o personagem na direção do dash
                controller.Move(dashDirection * (dashSpeed * Time.deltaTime));
            
                dashTimer -= Time.deltaTime;

                if (dashTimer <= 0)
                {
                    isDashing = false;
                }
                return;
            }

        }
       
        Vector3 camForward = cameraMainTransform.forward;
        Vector3 camRight = cameraMainTransform.right;

        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * moveInput.y + camRight * moveInput.x;

        controller.Move(moveDir * (moveSpeed * Time.deltaTime));

        if (moveDir.magnitude > 0.1f && !isAttacking)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                if (audioSource != null && footstepSound != null)
                {
                    audioSource.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
                    
                    audioSource.PlayOneShot(footstepSound, 0.4f);
                }
                stepTimer = stepInterval;
            }
        }
        else
        {
            if (stepTimer <= 0.15f)
            {
                stepTimer = 0.15f;
            }

            if (audioSource != null) audioSource.pitch = 1f;

        }

        // Rotaciona apenas se houver movimento
        if (!isAttacking && moveDir.sqrMagnitude > 0.05f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            playerModel.rotation = Quaternion.Slerp(playerModel.rotation, targetRotation, rotationSpeed * Time.deltaTime);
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
                hasArtifact = false;
                currentWave++;
                Debug.Log($"Extraction OK, Starting new wave {currentWave}");
                
                
                //Horda
                EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
                if (spawner != null)
                {
                    spawner.maxMinionsOnScreen += 3;
                    if(spawner.timeBetweenSpawns > 1f) spawner.timeBetweenSpawns -= 0.5f;

                    if (currentWave >= 3)
                    {
                        spawner.SpawnBoss();
                    }
                }
                
                //Loop
                RespawnArtifact();
                
                int xpFaltante = xpToNextLevel - currentXP;
                GainXP(xpFaltante);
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

    private void RespawnArtifact()
    {
        if (artifactPrefab != null && artifactSpawnPoints.Length > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, artifactSpawnPoints.Length);
            
            Instantiate(artifactPrefab, artifactSpawnPoints[randomIndex].position, Quaternion.identity);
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
        if (!isAttacking && !isDashing && meleeHitbox != null && attackPivot != null)
        {
            Vector3 camForward = cameraMainTransform.forward;
            camForward.y = 0;
            camForward.Normalize();

            if (camForward != Vector3.zero)
            {
                playerModel.rotation = Quaternion.LookRotation(camForward);
                
            }
            
            isAttacking = true;
            if (audioSource != null && attackSound != null)
            {
                audioSource.PlayOneShot(attackSound, 0.8f);
            }

            if (weaponTrail != null)
            {
                weaponTrail.Clear();
                weaponTrail.emitting = true;
            }

            StartCoroutine(SwingHitbox());

        }
    }

    private IEnumerator SwingHitbox()
    {
        float timePassed = 0f;
        
        //Posição inicial, o braço atras na direita
        Quaternion startRot = Quaternion.Euler(0, 90f, 0);
        
        //Posição final : o braço cruzando para a esquerda
        Quaternion endRot = Quaternion.Euler(0, -90f, 0);
        
        //Prepara o ataque garantindo que o eixo esta na posição inicial
        attackPivot.localRotation = startRot;
        meleeHitbox.SetActive(true);
        
        //Faz o movimento de varredura durar exatos attackDuration
        while (timePassed < attackDuration)
        {
            timePassed += Time.deltaTime;
            float percent = timePassed / attackDuration;
            
            
            //Gira o pivot
            attackPivot.localRotation = Quaternion.Slerp(startRot, endRot, percent);
            yield return null;
        }
        
        //Fim do ataque
        meleeHitbox.SetActive(false);
        isAttacking = false;
        
        if(weaponTrail != null) weaponTrail.emitting = false;
        attackPivot.localRotation = Quaternion.identity;
    }

    private void TryDash(InputAction.CallbackContext context)
    {
        if(!isDashing && currentStamina >= dashStaminaCost)
        {
            currentStamina -= dashStaminaCost;
            isDashing = true;
            dashTimer = dashDuration;
            
            //Calcula a direção baseada na camera
            Vector3 camForward = cameraMainTransform.forward;
            Vector3 camRight = cameraMainTransform.right;
            camForward.y = 0; camRight.y = 0;
            camForward.Normalize(); camRight.Normalize();
            
            Vector3 moveDir = camForward * moveInput.y + camRight * moveInput.x;
            if (moveDir.magnitude > 0.1f)
            {
                dashDirection = moveDir.normalized;
            }
            else
            {
                dashDirection = playerModel.forward;
            }
        }
    }
    
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log("Vida restante: " + currentHealth);

        if (bloodParticlePrefab != null)
        {
            Vector3 spawnPos = transform.position + new Vector3(0,1f,0);
            Instantiate(bloodParticlePrefab, spawnPos, Quaternion.identity);
        }

        if(GameJuice.instance!=null) GameJuice.instance.TriggerShake(1f);
        lastDamageTime = Time.time;
        healthRegenTimer = 0f;
        

        UpdateHealthUI();
        
        if (currentHealth <= 0)
        {
            Die();
            
        }
    }

    private void HandleRegeneration()
    {
        //Stamina Regen
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate *  Time.deltaTime;
            if(currentStamina > maxStamina) currentStamina = maxStamina;
            
            //Atualiza a barra no ecra
            if (StaminaBarFill != null)
            {
                StaminaBarFill.fillAmount = currentStamina / maxStamina;
            }
        }
        
        //Health Regen
        if (currentHealth < maxHealth && currentHealth > 0)
        {
            if (Time.time >= lastDamageTime + delayAfterDamage)
            {
                healthRegenTimer += Time.deltaTime;

                if (healthRegenTimer >= timeToRegenOneHeart)
                {
                    currentHealth++;
                    UpdateHealthUI();
                    
                    healthRegenTimer = 0f;
                }
            }
        }
    }

    private void Die()
    {
        if(bgmSource != null) bgmSource.Stop();
        if(gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverText != null)
        {
            gameOverText.text = "Você morreu! \n\nWave :" + (currentWave - 1);
        }
        
        EndGame();
    }

    public void UpdateHealthUI()
    {
        if (healthOrbMaterial != null)
        {
            float fillValue = (float)currentHealth / maxHealth;
            
            healthOrbMaterial.SetFloat("_FillAmount", fillValue);

            if (healthText != null)
            {
                healthText.text = currentHealth + "/" + maxHealth;
            }
        }
    }
    
    public void UpdateXpUI()
    {
        if (xpBarFill != null)
        {
            xpBarFill.fillAmount = (float)currentXP / xpToNextLevel;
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

    public void GainXP(int amount)
    {
        currentXP += amount;
        Debug.Log($"XP: {currentXP} / {xpToNextLevel}");
        
        UpdateXpUI();

        if (currentXP >= xpToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentXP -= xpToNextLevel;
        currentLevel++;
        xpToNextLevel += 3;
        
        UpdateXpUI();

        Debug.Log($"Level UP! Nivel:{currentLevel}");

        if (upgradeManager != null)
        {
            upgradeManager.ShowUpgradeScreen();
        }
    }
}