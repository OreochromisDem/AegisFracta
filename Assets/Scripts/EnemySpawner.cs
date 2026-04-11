using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Config de horda")] 
    public GameObject minionPrefab;
    public GameObject bossPrefab;
    public GameObject rangedPrefab;
    public Transform[] spawnPoints;
    public float timeBetweenSpawns = 3f;
    public int maxMinionsOnScreen = 10;

    private int currentMinions = 0;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Começa a chamar a funçao de criar mobs
        InvokeRepeating(nameof(SpawnMinion),2f,timeBetweenSpawns);
    }

    void SpawnMinion()
    {
        // Limite
        if (currentMinions >= maxMinionsOnScreen) return;
        
        // Sorteia um ponto e cria a posição final com o Offset
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform chosenPoint = spawnPoints[randomIndex];
        
        Vector3 randomOffSet = new Vector3(Random.Range(-2f,2f), 0f, Random.Range(-2f,2f));
        Vector3 finalPosition = chosenPoint.position + randomOffSet;
        
        // --- A MÁGICA DA PROBABILIDADE ---
        // Joga um dado de 0 a 100
        int chance = Random.Range(0, 100);

        if (chance < 30) // 30% de chance de ser um Atirador
        {
            Instantiate(rangedPrefab, finalPosition, chosenPoint.rotation);
        }
        else // 70% de chance de ser o Minion Corpo a Corpo normal
        {
            Instantiate(minionPrefab, finalPosition, chosenPoint.rotation);
        }
        
        // Agora sim a conta bate perfeitamente, pois só 1 monstro foi criado!
        currentMinions++;
    }

    public void MinionDied()
    {
        currentMinions--;
    }

    public void SpawnBoss()
    {
        if(bossPrefab == null || spawnPoints.Length == 0) return;
        
        int randomIndex = Random.Range(0,spawnPoints.Length);
        Transform chosenPoint = spawnPoints[randomIndex];
        
        Instantiate(bossPrefab,chosenPoint.position, chosenPoint.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
