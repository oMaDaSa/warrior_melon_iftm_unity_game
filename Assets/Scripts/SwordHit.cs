using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordHit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        Debug.Log("Encostou");
        Destroy(other);
        Debug.Log(gameObject.tag);
        Debug.Log(other.name);
        // PlayerInventory playerInventory = other.GetComponent<PlayerInventory>();

        // if(gameObject.tag == "Coin") {
        //     playerInventory.GoldCollected();
        // }
        // if(gameObject.tag == "Potion") {
        //     playerInventory.PotionCollected();
        // }
        // if(gameObject.tag == "Chest") {
        //     playerInventory.ChestCollected();
        // }
        // gameObject.SetActive(false);
    }
}
