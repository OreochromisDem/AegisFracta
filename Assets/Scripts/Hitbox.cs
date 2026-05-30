using System;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    private PlayerController playerStats;

    private void Start()
    {
        // Puxa o cérebro principal do jogador que está no objeto pai (Aiko)
        playerStats = GetComponentInParent<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                // Verifica se achou o Player. Se sim, usa o dano dele (com os upgrades!). Se não, bate 1.
                int finalDamage = (playerStats != null) ? playerStats.attackDamage : 1;
                
                enemyHealth.TakeDamage(finalDamage);
            }
            
            if (GameJuice.instance != null)
            {
                GameJuice.instance.TriggerHitStop(0.08f);
            }

            // Desliga a própria hitbox após acerto
            gameObject.SetActive(false);
        }
    }
}