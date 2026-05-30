using System.Collections; // Necessário para usar IEnumerator
using UnityEngine;
using UnityEngine.AI;

public class RangedEnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private Animator animator; // Referência para controlar as animações

    [Header("Configurações de combate")] 
    public float attackRange = 10f;
    public float fireRate = 2f;
    public float attackWindUp = 0.5f; // Tempo de antecipação até o projétil nascer
    
    private float fireCooldown = 0f;
    private bool isAttacking = false; // Impede outras ações durante a animação

    [Header("Refs do tiro")] 
    public GameObject projPrefab;
    public Transform firePoint;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        // Busca automática do Animator no modelo 3D filho (AeMonster1)
        animator = GetComponentInChildren<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null || !agent.enabled) return;
        
        // Alimenta o parâmetro "Speed" do Animator para rodar a animação de Walk/Idle
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
        }

        // Se o monstro estiver executando a animação de ataque, interrompe a lógica do Update
        if (isAttacking) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            
            // Mira suave em direção ao jogador enquanto espera o cooldown
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
            }
            
            fireCooldown -= Time.deltaTime;
            if (fireCooldown <= 0f)
            {
                // Inicia a rotina de ataque sincronizada
                StartCoroutine(AttackRoutine());
                fireCooldown = fireRate;
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        // Força o monstro a olhar exatamente para o jogador no instante do início do ataque
        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(lookDir);
        }

        // Dispara o gatilho mestre. O Animator Override Controller se encarrega de trocar o clipe pelo Ranged!
        if (animator != null)
        {
            animator.SetTrigger("Attack_Ranged");
        }

        // 1. ANTECIPAÇÃO (WindUp): Espera o monstro fazer o movimento de preparação do tiro
        yield return new WaitForSeconds(attackWindUp);

        // 2. DISPARO: Cria o projétil exatamente no frame correto da animação
        if (projPrefab != null && firePoint != null)
        {
            Instantiate(projPrefab, firePoint.position, firePoint.rotation);
        }

        // 3. RECUPERAÇÃO: Espera a animação finalizar o movimento antes de liberar o monstro para andar de novo
        // Um valor de 0.5 segundos costuma ser excelente para o "follow-through" do disparo
        yield return new WaitForSeconds(0.5f);

        isAttacking = false;
    }
}