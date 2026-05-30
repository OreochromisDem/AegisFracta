using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GuardianAI : MonoBehaviour
{
    public enum AIState { Patrol, Chase, Attack }
    public AIState currentState = AIState.Patrol;
    
    [Header("IA configs")]
    public Transform player;

    public float visionRange = 10f; 
    public float attackRange = 1.5f;

    [Header("Patrol Settings")] 
    public float patrolRadius = 8f;
    public float patrolWaitTime = 2f;
    private float waitTimer = 0f;
    private Vector3 startPosition;
    
    [Header("Combat")] 
    public int damage = 1;
    public float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;
    public float attackWindUp = 0.5f;
    private bool isAttacking = false;
    
    private PlayerController playerScript;
    private NavMeshAgent agent;
    private Animator animator;
    
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();

        startPosition = transform.position;

        if (player == null)
        {
            player = GameObject.FindObjectOfType<PlayerController>().transform;
        }

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();
        }

        SetNewPatrolDestination();
    }

    void Update()
    {
        if (player == null || playerScript == null) return;

        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }
        
        if (!playerScript.enabled)
        {
            agent.isStopped = true;
            return;
        }

        if (isAttacking) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case AIState.Patrol:
                PatrolBehavior(distanceToPlayer);
                break;
            case AIState.Chase:
                ChaseBehavior(distanceToPlayer);
                break;
            case AIState.Attack:
                AttackBehavior(distanceToPlayer);
                break;
        }
    }

    
    private void PatrolBehavior(float distanceToPlayer)
    {
        agent.isStopped = false;
        
        // Detecta se o jogador entrou na visão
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
                waitTimer = 0f; // Zera o cronômetro para a próxima parada
            }
        }
    }
    
    private void ChaseBehavior(float distanceToPlayer)
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
        
        // Se o jogador sair da visão, desiste e volta a patrol
        if (distanceToPlayer > visionRange)
        {
            currentState = AIState.Patrol;
            SetNewPatrolDestination();
            return;
        }
        
        // Se chegar perto, muda o estado para ataque
        if (distanceToPlayer <= attackRange)
        {
            currentState = AIState.Attack;
        }
    }

    private void AttackBehavior(float distanceToPlayer)
    {
        agent.isStopped = true;
        
        // Se o jogador usar o dash e sair do alcance, volta a perseguir
        if (distanceToPlayer > attackRange)
        {
            currentState = AIState.Chase;
            return;
        }
        
        // Bate se o cooldown permitir
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        // 1. Mira no jogador antes de bater
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);

        // 2. Dispara a animação no Animator Mestre
        if (animator != null) animator.SetTrigger("Attack_Normal");

        // 3. Espera a antecipação do golpe
        yield return new WaitForSeconds(attackWindUp);

        // 4. Calcula a distância DE NOVO. Se o jogador fugiu no meio da animação, o ataque erra!
        float currentDistance = Vector3.Distance(transform.position, player.position);
        if (currentDistance <= attackRange + 0.5f) // Margem de acerto para não ser frustrante
        {
            playerScript.TakeDamage(damage);
        }

        // 5. Espera o resto da animação terminar
        float recoveryTime = attackCooldown - attackWindUp;
        if (recoveryTime > 0)
        {
            yield return new WaitForSeconds(recoveryTime);
        }

        // Libera o monstro para andar novamente
        isAttacking = false;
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

    private void AttackPlayer()
    {
        playerScript.TakeDamage(damage);
        lastAttackTime = Time.time;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        if (Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startPosition, patrolRadius);
        }
    }
}