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
        
        //Calcula a distancia entre a esfera e o jogador
        float distance =  Vector3.Distance(transform.position, playerTransform.position);
        
        //Se o jogador entrou no raio do imã
        if (distance <= playerScript.magnetRadius || isMagnetic)
        {
            isMagnetic = true;
            
            transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, moveSpeed * Time.deltaTime);
            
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
