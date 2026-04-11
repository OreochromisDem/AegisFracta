using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    public GameObject xpOrbPrefab;

    [Header("Game feel")] 
    public Renderer enemyRenderer;
    private Color originalColor;
    private string colorPropertyName = "_BaseColor";
    public GameObject bloodParticlePrefab;
    public GameObject floatingTextPrefab;

    [Header("Atributos")] 
    public int maxHealth = 1;
    public int currentHealth;
    public bool isBoss = false;
    
    private NavMeshAgent agent;
    private Transform player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
       
        
        agent = GetComponent<NavMeshAgent>();
        
        //Procura o jogador na cena
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        
        PlayerController playerScript = p.GetComponent<PlayerController>();
        if (playerScript != null)
        {
            int bonusHealth = (playerScript.currentWave - 1) / 2;
            maxHealth += bonusHealth;

            if (agent != null)
            {
                agent.speed += (playerScript.currentWave * 0.15f);
            }
                
        }
        
        currentHealth = maxHealth;
        if (enemyRenderer != null)
        {
            //Checa se o shader novo usa "_BaseColor" em vez de "_Color"
            if (enemyRenderer.material.HasProperty(colorPropertyName))
            {
                originalColor = enemyRenderer.material.GetColor(colorPropertyName);
            }
            else
            {
                // Se não achar, salva a cor branca por padrão e AVISA no console sem travar o jogo!
                Debug.LogWarning($"Atenção: O Shader não usa o nome '{colorPropertyName}'. O monstro não vai piscar direito.");
                originalColor = Color.white; 
            }
        }
        
    }

    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;

        if (bloodParticlePrefab != null)
        {
            Vector3 spawnPos = transform.position + new Vector3(0, 1f, 0);
            Instantiate(bloodParticlePrefab, spawnPos,Quaternion.identity);
        }
        
        //Dano Text
        if (floatingTextPrefab != null)
        {
            //Instancia acima da cabeça do monstro
            Vector3 textPos = transform.position + new Vector3(0, 2f, 0);
            GameObject textObj = Instantiate(floatingTextPrefab, textPos, Quaternion.identity);
            
            //Passa o valor do dano para a text
            textObj.GetComponent<TextMeshPro>().text = damageAmount.ToString();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if(enemyRenderer != null) StartCoroutine(FlashWhite());
            if (agent != null && player != null) StartCoroutine(ApplyKnockback());
        }
    }

    private IEnumerator FlashWhite()
    {
        if (enemyRenderer != null && enemyRenderer.material.HasProperty(colorPropertyName))
        {
            enemyRenderer.material.SetColor(colorPropertyName, Color.white);
            yield return new WaitForSecondsRealtime(0.1f);
            enemyRenderer.material.SetColor(colorPropertyName, originalColor);
        }
    }
   

    private IEnumerator ApplyKnockback()
    {
        //Calcula direção oposta ao jogador
        Vector3 knockbackDirection = (transform.position - player.position).normalized;
        knockbackDirection.y = 0;

        float knockbackTime = 0.15f;
        float knockbackSpeed = 12f;

        float timer = 0;

        while (timer < knockbackTime)
        {
            timer += Time.deltaTime;
            
            if (agent.isActiveAndEnabled)
            {
                agent.Move(knockbackDirection * (knockbackSpeed * Time.deltaTime));
            }
            
            yield return null;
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
