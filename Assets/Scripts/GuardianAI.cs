using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class GuardianAI : MonoBehaviour
{
    [Header("IA configs")]
    public Transform player; // Referencia de quem Guardian ira seguir

    public float visionRange = 10f; //  Distancia para ele começar a correr atras
    public float catchDistance = 1.5f;
    private NavMeshAgent agent;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (player == null)
        {
            player = GameObject.FindObjectOfType<PlayerController>().transform;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;
        
        //Calcula a distancia exata entre o guardian e o Playeer
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        //Case 1:
        if (distanceToPlayer <= catchDistance)
        {
            agent.isStopped = true;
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

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, catchDistance);
    }
}
