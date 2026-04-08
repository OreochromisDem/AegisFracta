using UnityEngine;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine.InputSystem;


public class GameJuice : MonoBehaviour
{
    //Singleton para que qualquer script possa achar este
    public static GameJuice instance;
    
    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if(instance == null) instance = this;
        
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void TriggerHitStop(float duration = 0.05f)
    {
        //Se ja estiver congelado, não tente novamente
        if (Time.timeScale == 0f) return;
        
        StartCoroutine(HitStopRoutine(duration));
        
    }

    public void TriggerShake(float force = 1f)
    {
        if (impulseSource != null)
        {
            impulseSource.GenerateImpulseWithForce(force);
        }
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        //Congela o jogo 
        Time.timeScale = 0f;
        
        yield return new WaitForSecondsRealtime(duration);
        
        //Descongela
        Time.timeScale = 1f;
    }
    
}
