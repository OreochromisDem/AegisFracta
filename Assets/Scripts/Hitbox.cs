using System;
using UnityEngine;



public class Hitbox : MonoBehaviour
{
    public int attackDamage = 1;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            //Pega o script da vida do inimigo
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }
            
            GameJuice.instance.TriggerHitStop(0.08f);
            

            //Desliga a própria hitbox após acerto
            gameObject.SetActive(false);
        }
    }
}
