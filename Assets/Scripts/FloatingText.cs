using UnityEngine;
using TMPro;
public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float destroyTime = 1f;

    private TextMeshPro textMesh;
    private Color textColor;
    private Transform camTransform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textMesh = GetComponent<TextMeshPro>();
        textColor = textMesh.color;
        //Destroy após 1 seg
        Destroy(gameObject, destroyTime);
        
        if(Camera.main != null) camTransform = Camera.main.transform;
        
        transform.position += new Vector3(Random.Range(-0.5f, 0.5f),0, Random.Range(-0.5f,0.5f));
    }

    // Update is called once per frame
    void Update()
    {
        //Faz o text subir
        transform.position += Vector3.up * moveSpeed * Time.deltaTime;

        if (camTransform != null)
        {
            transform.rotation = camTransform.rotation;
        }
        
        //Fade out
        textColor.a -= Time.deltaTime / destroyTime;
        textMesh.color = textColor;
    }
}
