using UnityEngine;
using UnityEngine.AI;

public class RangedEnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    [Header("Configurações de combate")] 
    public float attackRange = 10f;

    public float fireRate = 2f;
    
    private float fireCooldown = 0f;

    [Header("Refs do tiro")] 
    public GameObject projPrefab;

    public Transform firePoint;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null && !agent.enabled) return;
        
        float distanceToPlayer= Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
            
            //Mira
            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0;
            transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
            
            fireCooldown -= Time.deltaTime;
            if (fireCooldown <= 0f)
            {
                Shoot();
                fireCooldown = fireRate;
            }
        }
    }

    private void Shoot()
    {
        if (projPrefab != null && firePoint != null)
        {
            Instantiate(projPrefab, firePoint.position, firePoint.rotation);
        }
    }
}
