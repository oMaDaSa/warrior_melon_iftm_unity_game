using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public GameObject sword; 
    int damage = 30;
    public GameObject attackPoint;
    public GameObject attackVisual;
    public float attackRange;

    void Update()
    {
    if (Input.GetKeyDown(KeyCode.Mouse0))
    {
        // Debug.Log("Space key was pressed.");
        // StartCoroutine(VisualAttackShow());
        Atacar();
    }
    }

    void Atacar() {
        Collider[] hitColliders = Physics.OverlapSphere(attackPoint.transform.position, attackRange);
        Debug.Log("Atacou");
        StartCoroutine(VisualAttackShow());
        foreach (Collider hitCollider in hitColliders)
        {
            if(hitCollider.tag == "Enemy") {
                Destroy(hitCollider.gameObject);
            }
        }
    }

    IEnumerator VisualAttackShow () {
        attackVisual.SetActive(true);
        yield return new WaitForSeconds(0.2f);
        attackVisual.SetActive(false);
    }

}
