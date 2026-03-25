using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MiniBossAI : MonoBehaviour
{
    [Header("Base configuration")] 
    public Transform player;

    public int damage = 2;

    [Header("Chase configuration")] 
    public float chargeRange = 8f; //8m -> prepara o pulo
    public float windUpTime = 1f;
    public float chargeSpeed = 20f;
    public float chargeDuration = 0.5f;
    public float cooldownTime = 3f; //Tempo ateo proximo ataque
    
    private NavMeshAgent agent;
    private PlayerController playerScript;
    private bool isAttacking = false;
    private float normalSpeed;
    private float nextChargeTime = 0f;
    
    //Para o efeito visual de "aviso"
    private MeshRenderer meshRenderer;
    private Color normalColor;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        normalSpeed = agent.speed;
        
        //Pega a cor original para poder voltar normal depois de ficar vermelho
        meshRenderer = GetComponent<MeshRenderer>();
        if(meshRenderer != null) normalColor = meshRenderer.material.color;
       
        if (player == null)
        {
            player = GameObject.FindObjectOfType<PlayerController>().transform;
        }

        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();
        }

        if (playerScript != null)
        {
            int wave = playerScript.currentWave;

            if (wave >= 3)
            {
                int scaleFactor = wave - 3;
                
                damage += (scaleFactor/2);

                EnemyHealth myHealth = GetComponent<EnemyHealth>();
                if (myHealth != null)
                {
                    myHealth.maxHealth += (scaleFactor * 3);
                    myHealth.currentHealth += myHealth.maxHealth;
                }
                
                chargeSpeed += scaleFactor;
            }
        }
        
        
    }

    // Update is called once per frame
    void Update()
    {
        //Se estiver atacando ou player morto, não faça nada
        if(player == null || playerScript == null || isAttacking || !playerScript.enabled) return; 
        
        agent.isStopped = false;
        agent.SetDestination(player.position);
        
        float distance = Vector3.Distance(transform.position, player.position);
        
        //Se chegou perto o suficiente, começa o combo do ataque
        if (distance <= chargeRange && Time.time >= nextChargeTime)
        {
            StartCoroutine(ChargeAttack());
        }
        
    }

    IEnumerator ChargeAttack()
    {
        isAttacking = true;
        agent.isStopped = true; 
        
        //Preparation
        if(meshRenderer != null) meshRenderer.material.color = Color.darkRed;
        
        //Vira de frente para o player para mirar
        Vector3 targetDirection = (player.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(new Vector3(targetDirection.x, 0, targetDirection.z));
        
        //Espera 1 seg para o jogador ter tempo de reaction
        yield return new WaitForSeconds(windUpTime);
        
        //Action
        if(meshRenderer != null) meshRenderer.material.color = normalColor;
        
        Vector3 targetPosition  = player.position;
        
        agent.speed = chargeSpeed;
        agent.acceleration = 100f;
        agent.isStopped = false;
        agent.SetDestination(targetPosition);
        
        yield return new WaitForSeconds(chargeDuration);
        
        
        //Recovery
        agent.speed = normalSpeed;
        agent.acceleration = 8f;
        nextChargeTime = Time.time + cooldownTime;
        
        isAttacking = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && playerScript != null)
        {
            playerScript.TakeDamage(damage);
        }
    }
    
    
}
