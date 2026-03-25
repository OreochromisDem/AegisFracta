using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Config de horda")] 
    public GameObject minionPrefab;
    public GameObject bossPrefab;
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
        //Limite
        if (currentMinions >= maxMinionsOnScreen) return;
        
        //Sorteia um numero
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform chosenPoint = spawnPoints[randomIndex];
        
        Vector3 randomOffSet = new Vector3(Random.Range(-2f,2f), 0f, Random.Range(-2f,2f));
        Vector3 finalPosition = chosenPoint.position + randomOffSet;
        
        //Cria o clone do minion sorteado
        Instantiate(minionPrefab, finalPosition, chosenPoint.rotation);
        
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
