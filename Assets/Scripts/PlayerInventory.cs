using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerInventory : MonoBehaviour {

    public int playerHealth;
    public int gold;
    
    public TextMeshProUGUI lifeText;
    public TextMeshProUGUI goldText;

    public void GoldCollected()
    {
        gold++;
    }

    public void ChestCollected()
    {
        gold += 5;
        goldText.text = gold.ToString();
    }

    public void PotionCollected()
    {
        playerHealth += 25;
        if(playerHealth > 100) {
            playerHealth = 100;
        }
    }

    public void SpikeCollected()
    {
        playerHealth -= 40;
        if(playerHealth <= 0) {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene("GameOver");
        }
    }

    void Update() {
        lifeText.text = playerHealth.ToString();
        goldText.text = gold.ToString();
        if(gold >= 10) {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene("Créditos");
        }
    }
}
