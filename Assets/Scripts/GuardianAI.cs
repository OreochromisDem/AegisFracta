using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GuardianAI : MonoBehaviour
{
    [Header("IA configs")]
    public Transform player; // Referencia de quem Guardian ira seguir

    public float visionRange = 10f; //  Distancia para ele começar a correr atras
    public float attackRange = 1.5f;

    [Header("Combat")] 
    public int damage = 1;
    public float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;
    private PlayerController playerScript;
    private NavMeshAgent agent;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            player = GameObject.FindObjectOfType<PlayerController>().transform;
        }

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player ==null || playerScript! == null) return;

        if (!playerScript.enabled)
        {
            agent.isStopped = true;
            return;
        }
        
        //Calcula a distancia exata entre o guardian e o Playeer
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        //Case 1:
        if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;

            //Verifica se ja passou tempo suficiente desde o ultimo golpe
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                AttackPlayer();
            }
            Debug.Log("Se lascou");
            
            //Adicionamos restart ou fim depois aqui.
        }
        //Case: 2 Player entra no campo de visão
        else if (distanceToPlayer <= visionRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position); //Manda a IA para a posição do player.
        }
        else
        {
            agent.isStopped = true;// Desliga o motor para o mesmo não andar atoa.
        }
        
    }

    private void AttackPlayer()
    {
        //Avisa para o player, TOMA DANO
        playerScript.TakeDamage(damage);

        //Reseta o cronometro.
        lastAttackTime = Time.time;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
