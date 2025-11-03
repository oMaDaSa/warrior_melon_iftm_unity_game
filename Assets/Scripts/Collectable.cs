using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectable: MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        Debug.Log(gameObject.tag);
        PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();

        if(gameObject.tag == "Coin") {
            playerInventory.GoldCollected();
        }
        if(gameObject.tag == "Potion") {
            playerInventory.PotionCollected();
        }
        if(gameObject.tag == "Chest") {
            playerInventory.ChestCollected();
        }
        if(gameObject.tag == "Spike") {
            playerInventory.SpikeCollected();
        }
        gameObject.SetActive(false);
    }
}