using UnityEngine;

public class XpOrb : MonoBehaviour
{
    public int xpAmount = 1;
    public float moveSpeed = 8f;

    private Transform playerTransform;
    private PlayerController playerScript;
    private bool isMagnetic = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerScript =  playerObj.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (playerTransform == null || playerScript == null) return;
        
        // 1. Cria um alvo imaginário no centro do corpo do jogador (Y + 1)
        Vector3 targetPos = playerTransform.position + Vector3.up * 1f;

        // 2. Calcula a distância entre a esfera e o jogador
        float distance =  Vector3.Distance(transform.position, targetPos);
        
        // 3. Se o jogador entrou no raio do ímã
        if (distance <= playerScript.magnetRadius || isMagnetic)
        {
            isMagnetic = true;
            
            // Move em direção ao peito (targetPos) e não ao chão
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            
            moveSpeed += 15f * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && playerScript != null)
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.GainXP(xpAmount);
                Destroy(gameObject);
            }
        }
    }
}
