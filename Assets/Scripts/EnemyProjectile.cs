using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 1;
    public float lifeTime = 4f;
    
    public GameObject impactEffect;
    public GameObject parryPrefab;
    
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
        }
        else
        {
            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, transform.rotation);
            }
        }
        
        Destroy(gameObject);
        
        
    }
    
    
}
