using UnityEngine;
using System.Collections;
public class EnemyHealth : MonoBehaviour
{
    public GameObject xpOrbPrefab;

    [Header("Game feel")] 
    public Renderer enemyRenderer;
    private Color originalColor;

    [Header("Atributos")] 
    public int maxHealth = 1;
    public int currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        if(enemyRenderer != null) originalColor = enemyRenderer.material.color;
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (currentHealth <= 0)
        {
            Die();
        }

        if (enemyRenderer != null) StartCoroutine(FlashWhite());
    }

    private IEnumerator FlashWhite()
    {
        enemyRenderer.material.color = Color.white;
        
        yield return new WaitForSecondsRealtime(0.1f);
        
        enemyRenderer.material.color = originalColor;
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
