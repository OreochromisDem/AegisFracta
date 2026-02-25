using System;
using UnityEngine;

public class Hitbox : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            //Destroi o inimigo
            Destroy(other.gameObject);

            //Desliga a própria hitbox após acerto
            gameObject.SetActive(false);
        }
    }
}
