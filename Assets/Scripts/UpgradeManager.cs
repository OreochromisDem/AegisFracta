using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public GameObject levelUpPanel;

    public PlayerController player;

    public Hitbox playerHitbox;

    public void ShowUpgradeScreen()
    {
        levelUpPanel.SetActive(true);
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }


    public void ChooseUpgrade(int upgradeID)
    {
        switch (upgradeID)
        {
            case 1: // Life
                player.maxHealth += 1;
                player.currentHealth = player.maxHealth; // Heal
                player.UpdateHealthUI();
                break;
            case 2: //DMG
                if (playerHitbox != null) playerHitbox.attackDamage += 1;
                break;
            case 3: //Stamina
                player.dashStaminaCost -= 10f;
                if(player.dashStaminaCost < 10f) player.dashStaminaCost = 10f;
                break;
        }

        ResumeGame();
    }

    private void ResumeGame()
    {
        levelUpPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1;
    }
    
}
