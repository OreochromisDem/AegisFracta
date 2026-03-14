using UnityEngine;

public class XpOrb : MonoBehaviour
{
    public int xpAmount = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.GainXP(xpAmount);
                Destroy(gameObject);
            }
        }
    }
}
