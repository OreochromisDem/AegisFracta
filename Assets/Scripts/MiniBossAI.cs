using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MiniBossAI : MonoBehaviour
{
    
    public enum AIState { Patrol, Chase, Charge, MeleeAttack }
    public AIState currentState = AIState.Patrol;

    [Header("Base configuration")] 
    public Transform player;
    public int damage = 2;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip roarSound;
    public AudioClip dashSound;

    [Header("Patrol configuration")]
    public float visionRange = 15f;      
    public float patrolRadius = 10f;
    public float patrolWaitTime = 2f;
    private float waitTimer = 0f;
    private Vector3 startPosition;

    [Header("Melee Attack configuration")] 
    public float meleeRange = 2.5f;     
    public float meleeWindUp = 0.5f;   
    public float meleeCooldown = 1.5f;  
    private float nextMeleeTime = 0f;

    [Header("Charge configuration")] 
    public float chargeRange = 8f; 
    public float windUpTime = 1f;
    public float preparationTime = 1f;
    public float chargeSpeed = 20f;
    public float chargeDuration = 0.5f;
    public float cooldownTime = 3f; 
    
    private NavMeshAgent agent;
    private PlayerController playerScript;
    private Animator animator; 
    
    private bool isAttacking = false;
    private bool isCharging = false; // NOVO: Para saber se ele está no meio do Dash
    private float normalSpeed;
    private float nextChargeTime = 0f;
    
    private SkinnedMeshRenderer meshRenderer;
    private Color normalColor;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        normalSpeed = agent.speed;
        startPosition = transform.position; 
        
        animator = GetComponentInChildren<Animator>();
        meshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        
        if(meshRenderer != null) normalColor = meshRenderer.material.color;
       
        if (player == null)
        {
            player = GameObject.FindObjectOfType<PlayerController>().transform;
        }

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();

            // --- SISTEMA DE ESCALONAMENTO (Nível 3+) ---
            int wave = playerScript.currentWave;
            if (wave >= 3)
            {
                int scaleFactor = wave - 3;
                damage += (scaleFactor / 2);

                EnemyHealth myHealth = GetComponent<EnemyHealth>();
                if (myHealth != null)
                {
                    myHealth.maxHealth += (scaleFactor * 3);
                    myHealth.currentHealth = myHealth.maxHealth; 
                }
                chargeSpeed += scaleFactor;
            }
        }
        
        SetNewPatrolDestination(); 
    }

    void Update()
    {
        if(player == null || playerScript == null || !playerScript.enabled) return; 
        
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        // Se ele estiver atacando, trava o cérebro
        if (isAttacking) return;
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        switch (currentState)
        {
            case AIState.Patrol:
                PatrolBehavior(distance);
                break;
            case AIState.Chase:
                ChaseBehavior(distance);
                break;
            case AIState.Charge:
                StartCoroutine(ChargeAttack());
                break;
            case AIState.MeleeAttack:
                StartCoroutine(MeleeAttackRoutine()); // NOVO: Chama a espadada
                break;
        }
    }

    private void PatrolBehavior(float distanceToPlayer)
    {
        agent.isStopped = false;

        if (distanceToPlayer <= visionRange)
        {
            currentState = AIState.Chase;
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;

            if (waitTimer >= patrolWaitTime)
            {
                SetNewPatrolDestination();
                waitTimer = 0f;
            }
        }
    }

    private void ChaseBehavior(float distanceToPlayer)
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
        
        if (distanceToPlayer > visionRange)
        {
            currentState = AIState.Patrol;
            SetNewPatrolDestination();
            return;
        }

        // A LÓGICA DE DECISÃO DE ATAQUE:
        // 1. Se estiver muito perto, dá a espadada (Ataque Normal)
        if (distanceToPlayer <= meleeRange && Time.time >= nextMeleeTime)
        {
            currentState = AIState.MeleeAttack;
        }
        // 2. Se estiver na distância média e a investida estiver pronta, dá o Charge
        else if (distanceToPlayer <= chargeRange && distanceToPlayer > meleeRange && Time.time >= nextChargeTime)
        {
            currentState = AIState.Charge;
        }
    }

    // --- O ATAQUE CORPO A CORPO NORMAL ---
    IEnumerator MeleeAttackRoutine()
    {
        isAttacking = true;
        agent.isStopped = true;

        // Vira pro jogador
        Vector3 targetDirection = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(new Vector3(targetDirection.x, 0, targetDirection.z));

        // Dispara o ataque normal no Animator
        if (animator != null) animator.SetTrigger("Attack_Normal");

        yield return new WaitForSeconds(meleeWindUp);

        // Calcula a distância de novo. Se a Aiko deu dash, ela desvia da espadada!
        float currentDistance = Vector3.Distance(transform.position, player.position);
        if (currentDistance <= meleeRange + 0.5f) 
        {
            playerScript.TakeDamage(damage);
        }

        // Tempo de recuperação da animação (ajuste conforme a sua animação)
        yield return new WaitForSeconds(1f);

        nextMeleeTime = Time.time + meleeCooldown;
        isAttacking = false;
        currentState = AIState.Chase;
    }

    // --- O ATAQUE DE INVESTIDA (CHARGE) ---
    IEnumerator ChargeAttack()
    {
        isAttacking = true;
        agent.isStopped = true; 
        
        // 1. O AVISO PARA O JOGADOR (Fica vermelho, ruge e mira)
        if(meshRenderer != null) meshRenderer.material.color = Color.red;
        if(audioSource != null && roarSound != null) audioSource.PlayOneShot(roarSound,1f);
        if(GameJuice.instance != null) GameJuice.instance.TriggerShake(0.5f);
        
        Vector3 targetDirection = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(new Vector3(targetDirection.x, 0, targetDirection.z));
        
        // NOVO: Espera o tempo de aviso (ex: 1 segundo) com o Boss travado encarando a Aiko
        yield return new WaitForSeconds(preparationTime);

        // 2. DISPARA A ANIMAÇÃO
        if (animator != null) animator.SetTrigger("Attack_Charge");
        
        // Espera o seu tempo perfeito de 0.1s para o pé dele sair do chão
        yield return new WaitForSeconds(windUpTime);
        
        // 3. O VOO (CHARGE)
        if(meshRenderer != null) meshRenderer.material.color = normalColor;
        if (audioSource != null && dashSound != null) audioSource.PlayOneShot(dashSound,1f);
        
        Vector3 targetPosition  = player.position;
        
        agent.speed = chargeSpeed;
        agent.acceleration = 100f;
        agent.isStopped = false;
        agent.SetDestination(targetPosition);
        
        isCharging = true; 
        
        yield return new WaitForSeconds(chargeDuration);
        
        isCharging = false; 
        
        agent.speed = normalSpeed;
        agent.acceleration = 8f;
        nextChargeTime = Time.time + cooldownTime;
        
        isAttacking = false;
        currentState = AIState.Chase;
    }

    private void SetNewPatrolDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * patrolRadius;
        randomDirection += startPosition;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, patrolRadius, 1))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // NOVO: Agora ele só dá dano de esbarrão se estiver no meio do voo do Charge!
        if (isCharging && other.CompareTag("Player") && playerScript != null)
        {
            playerScript.TakeDamage(damage);
            isCharging = false; // Garante que só bate uma vez por voo
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = new Color(1f, 0.5f, 0f); 
        Gizmos.DrawWireSphere(transform.position, chargeRange);

        // NOVO: Bolha vermelha para vermos o alcance da espadada
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeRange);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startPosition, patrolRadius);
        }
    }
}