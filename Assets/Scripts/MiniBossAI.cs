using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MiniBossAI : MonoBehaviour
{
    // A Máquina de Estados do Boss!
    public enum AIState { Patrol, Chase, Charge }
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

    [Header("Chase configuration")] 
    public float chargeRange = 8f; 
    public float windUpTime = 1f;
    public float chargeSpeed = 20f;
    public float chargeDuration = 0.5f;
    public float cooldownTime = 3f; 
    
    private NavMeshAgent agent;
    private PlayerController playerScript;
    private bool isAttacking = false;
    private float normalSpeed;
    private float nextChargeTime = 0f;
    
    private MeshRenderer meshRenderer;
    private Color normalColor;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        normalSpeed = agent.speed;
        startPosition = transform.position; // Grava a "casa" dele
        
        meshRenderer = GetComponent<MeshRenderer>();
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
        
        SetNewPatrolDestination(); // Começa a patrulhar
    }

    void Update()
    {
        if(player == null || playerScript == null || !playerScript.enabled) return; 
        
        // O ESCUDO DA COROUTINE: Se ele estiver voando/atacando, ignora a patrulha e a perseguição!
        if (isAttacking) return;
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        // O Cérebro da Máquina de Estados
        switch (currentState)
        {
            case AIState.Patrol:
                PatrolBehavior(distance);
                break;
            case AIState.Chase:
                ChaseBehavior(distance);
                break;
            case AIState.Charge:
                // Entra aqui, inicia o ataque e o "isAttacking" vai travar o Update até acabar
                StartCoroutine(ChargeAttack());
                break;
        }
    }

    // --- ESTADOS ---

    private void PatrolBehavior(float distanceToPlayer)
    {
        agent.isStopped = false;

        // Se o jogador entrar no campo de visão, ruge e vai atrás!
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
        
        // Se o jogador fugir para muito longe, o Boss volta a guardar o local dele
        if (distanceToPlayer > visionRange)
        {
            currentState = AIState.Patrol;
            SetNewPatrolDestination();
            return;
        }

        // Se chegou perto para o bote, e o fôlego (cooldown) recuperou
        if (distanceToPlayer <= chargeRange && Time.time >= nextChargeTime)
        {
            currentState = AIState.Charge;
        }
    }

    IEnumerator ChargeAttack()
    {
        isAttacking = true;
        agent.isStopped = true; 
        
        // Preparation
        if(meshRenderer != null) meshRenderer.material.color = Color.red;
        
        if(audioSource != null && roarSound != null) audioSource.PlayOneShot(roarSound,1f);
        
        if(GameJuice.instance != null) GameJuice.instance.TriggerShake(0.5f);
        
        Vector3 targetDirection = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(new Vector3(targetDirection.x, 0, targetDirection.z));
        
        yield return new WaitForSeconds(windUpTime);
        
        // Action
        if(meshRenderer != null) meshRenderer.material.color = normalColor;

        if (audioSource != null && dashSound != null) audioSource.PlayOneShot(dashSound,1f);
        
        Vector3 targetPosition  = player.position;
        
        agent.speed = chargeSpeed;
        agent.acceleration = 100f;
        agent.isStopped = false;
        agent.SetDestination(targetPosition);
        
        yield return new WaitForSeconds(chargeDuration);
        
        // Recovery
        agent.speed = normalSpeed;
        agent.acceleration = 8f;
        nextChargeTime = Time.time + cooldownTime;
        
        // TERMINOU O ATAQUE: Libera o Boss para voltar a perseguir
        isAttacking = false;
        currentState = AIState.Chase;
    }

    // --- APOIO ---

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
        if (other.CompareTag("Player") && playerScript != null)
        {
            playerScript.TakeDamage(damage);
        }
    }

    // O Bônus Visual para o Professor ver
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = new Color(1f, 0.5f, 0f); 
        Gizmos.DrawWireSphere(transform.position, chargeRange);

        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startPosition, patrolRadius);
        }
    }
}