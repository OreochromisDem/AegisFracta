using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 1;
    public float lifeTime = 4f;
    
    public GameObject impactEffect;
    public GameObject parryPrefab;
    private bool hasCollided = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * (speed * Time.deltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
       
        if (other.CompareTag("Enemy") || other.CompareTag("Projectile")) return;

       
        if (other.isTrigger && !other.CompareTag("Player") && !other.CompareTag("Weapon")) return;

        if (hasCollided) return;
        hasCollided = true;

        // 3. SISTEMA DE PARRY
        if (other.CompareTag("Weapon"))
        {
            if (parryPrefab != null)
            {
                Instantiate(parryPrefab, transform.position, Quaternion.identity);
            }
            Destroy(gameObject);
            return;
        }

      
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Destroy(gameObject); 
            return;
        }
        
        if (impactEffect != null)
        {
            Instantiate(impactEffect, transform.position, transform.rotation);
        }
        
        Destroy(gameObject); 
    }
        
        
    }
    

