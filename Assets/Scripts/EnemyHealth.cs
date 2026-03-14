using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public GameObject xpOrbPrefab;

    [Header("Atributos")] 
    public int maxHealth = 1;
    private int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.MinionDied();
        }

        if (xpOrbPrefab != null)
        {
            Instantiate(xpOrbPrefab,transform.position,Quaternion.identity);
        }
        
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
